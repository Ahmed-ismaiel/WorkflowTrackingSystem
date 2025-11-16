using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace WorkflowTrackingSystem.Application.Services
{
    public class ProcessService : IProcessService
    {
        private readonly IProcessRepository _processRepository;
        private readonly IProcessStepRepository _processStepRepository;
        private readonly IWorkflowRepository _workflowRepository;
        private readonly IValidationService _validationService;
        private readonly ILogger<ProcessService> _logger;

        public ProcessService(
            IProcessRepository processRepository,
            IProcessStepRepository processStepRepository,
            IWorkflowRepository workflowRepository,
            IValidationService validationService,
            ILogger<ProcessService> logger)
        {
            _processRepository = processRepository;
            _processStepRepository = processStepRepository;
            _workflowRepository = workflowRepository;
            _validationService = validationService;
            _logger = logger;
        }

        public async Task<ProcessResponseDto> StartProcessAsync(StartProcessDto dto)
        {
            try
            {
                var workflow = await _workflowRepository.GetWorkflowWithStepsAsync(dto.WorkflowId);

                if (workflow == null)
                    throw new ArgumentException($"Workflow with ID {dto.WorkflowId} not found");

                if (!workflow.Steps.Any())
                    throw new InvalidOperationException("Cannot start process: Workflow has no steps");

                var firstStep = workflow.Steps.OrderBy(s => s.StepOrder).First();

                var process = new Process
                {
                    WorkflowId = dto.WorkflowId,
                    Initiator = dto.Initiator,
                    Status = "Active",
                    CurrentStep = firstStep.StepName,
                    StartedAt = DateTime.UtcNow
                };

                await _processRepository.AddAsync(process);
                await _processRepository.SaveChangesAsync();

                var processSteps = new List<ProcessStep>();
                foreach (var workflowStep in workflow.Steps.OrderBy(s => s.StepOrder))
                {
                    var processStep = new ProcessStep
                    {
                        ProcessId = process.Id,
                        StepName = workflowStep.StepName,
                        AssignedTo = workflowStep.AssignedTo,
                        Status = workflowStep.StepName == firstStep.StepName ? "Pending" : "NotStarted",
                        ValidationRequired = workflowStep.RequiresValidation
                    };
                    processSteps.Add(processStep);
                }

                await _processStepRepository.AddRangeAsync(processSteps);
                await _processStepRepository.SaveChangesAsync();

                _logger.LogInformation("Process started: {ProcessId} for Workflow: {WorkflowId} by {Initiator}",
                    process.Id, workflow.Id, dto.Initiator);

                return await GetProcessByIdAsync(process.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting process for workflow {WorkflowId}", dto.WorkflowId);
                throw;
            }
        }

        public async Task<ProcessResponseDto> ExecuteStepAsync(ExecuteStepDto dto)
        {
            try
            {
                var process = await _processRepository.GetProcessWithDetailsAsync(dto.ProcessId);

                if (process == null)
                    throw new ArgumentException($"Process with ID {dto.ProcessId} not found");

                if (process.Status != "Active")
                    throw new InvalidOperationException($"Cannot execute step: Process status is '{process.Status}'");

                if (process.CurrentStep != dto.StepName)
                    throw new InvalidOperationException(
                        $"Cannot execute step '{dto.StepName}'. Current step is '{process.CurrentStep}'");

                var workflowStep = process.Workflow.Steps.FirstOrDefault(s => s.StepName == dto.StepName);

                if (workflowStep == null)
                    throw new ArgumentException($"Step '{dto.StepName}' not found in workflow");

                var processStep = await _processStepRepository.GetPendingStepAsync(dto.ProcessId, dto.StepName);

                if (processStep == null)
                    throw new InvalidOperationException($"Step '{dto.StepName}' is not pending");

                //  validation  
                if (workflowStep.RequiresValidation)
                {
                    var validationResult = await _validationService.ValidateStepAsync(
                        dto.ProcessId, dto.StepName, dto.Action, dto.PerformedBy);

                    processStep.ValidationPassed = validationResult.IsValid;
                    processStep.ValidationMessage = validationResult.Message;

                    if (!validationResult.IsValid)
                    {
                        processStep.Status = "ValidationFailed";
                        processStep.ExecutedAt = DateTime.UtcNow;
                        processStep.PerformedBy = dto.PerformedBy;
                        processStep.Action = dto.Action;
                        processStep.Comments = dto.Comments;

                        process.Status = "Failed";

                        _processStepRepository.Update(processStep);
                        _processRepository.Update(process);
                        await _processRepository.SaveChangesAsync();

                        _logger.LogWarning("Validation failed for Process {ProcessId}, Step {StepName}: {Message}",
                            dto.ProcessId, dto.StepName, validationResult.Message);

                        throw new InvalidOperationException($"Validation failed: {validationResult.Message}");
                    }
                }

                // Execute the step
                processStep.Status = dto.Action.ToLower() == "reject" ? "Rejected" : "Completed";
                processStep.PerformedBy = dto.PerformedBy;
                processStep.Action = dto.Action;
                processStep.ExecutedAt = DateTime.UtcNow;
                processStep.Comments = dto.Comments;

                _processStepRepository.Update(processStep);

                if (dto.Action.ToLower() == "reject")
                {
                    process.Status = "Rejected";
                    process.CompletedAt = DateTime.UtcNow;

                    _logger.LogInformation("Process {ProcessId} rejected at step {StepName} by {PerformedBy}",
                        dto.ProcessId, dto.StepName, dto.PerformedBy);
                }
                else
                {
                    // Move to next step or complete
                    if (workflowStep.NextStep == "Completed" || string.IsNullOrEmpty(workflowStep.NextStep))
                    {
                        process.Status = "Completed";
                        process.CurrentStep = "Completed";
                        process.CompletedAt = DateTime.UtcNow;

                        _logger.LogInformation("Process {ProcessId} completed", dto.ProcessId);
                    }
                    else
                    {
                        process.CurrentStep = workflowStep.NextStep;

                        var nextProcessStep = process.ProcessSteps.FirstOrDefault(ps => ps.StepName == workflowStep.NextStep);
                        if (nextProcessStep != null)
                        {
                            nextProcessStep.Status = "Pending";
                            _processStepRepository.Update(nextProcessStep);
                        }

                        _logger.LogInformation("Process {ProcessId} moved to step {NextStep}",
                            dto.ProcessId, workflowStep.NextStep);
                    }
                }

                _processRepository.Update(process);
                await _processRepository.SaveChangesAsync();

                return await GetProcessByIdAsync(process.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing step for process {ProcessId}", dto.ProcessId);
                throw;
            }
        }

        public async Task<ProcessResponseDto> GetProcessByIdAsync(int id)
        {
            var process = await _processRepository.GetProcessWithDetailsAsync(id);

            if (process == null)
                return null;

            return MapToProcessResponse(process);
        }

        public async Task<List<ProcessResponseDto>> GetProcessesAsync(
            int? workflowId, string status, string assignedTo)
        {
            var processes = await _processRepository.GetProcessesWithFiltersAsync(
                workflowId, status, assignedTo);

            return processes.Select(MapToProcessResponse).ToList();
        }

        private ProcessResponseDto MapToProcessResponse(Process process)
        {
            return new ProcessResponseDto
            {
                Id = process.Id,
                WorkflowId = process.WorkflowId,
                WorkflowName = process.Workflow?.Name,
                Initiator = process.Initiator,
                Status = process.Status,
                CurrentStep = process.CurrentStep,
                StartedAt = process.StartedAt,
                CompletedAt = process.CompletedAt,
                ProcessSteps = process.ProcessSteps
                    .OrderBy(ps => ps.Id)
                    .Select(ps => new ProcessStepResponseDto
                    {
                        Id = ps.Id,
                        StepName = ps.StepName,
                        AssignedTo = ps.AssignedTo,
                        Status = ps.Status,
                        PerformedBy = ps.PerformedBy,
                        Action = ps.Action,
                        ExecutedAt = ps.ExecutedAt,
                        Comments = ps.Comments,
                        ValidationRequired = ps.ValidationRequired,
                        ValidationPassed = ps.ValidationPassed,
                        ValidationMessage = ps.ValidationMessage
                    })
                    .ToList()
            };
        }
    }

   
}
