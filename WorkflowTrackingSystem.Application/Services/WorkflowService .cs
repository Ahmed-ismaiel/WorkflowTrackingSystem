using Microsoft.Extensions.Logging;

public class WorkflowService : IWorkflowService
{
    private readonly IWorkflowRepository _workflowRepository;
    private readonly IWorkflowStepRepository _stepRepository;
    private readonly ILogger<WorkflowService> _logger;

    public WorkflowService(
        IWorkflowRepository workflowRepository,
        IWorkflowStepRepository stepRepository,
        ILogger<WorkflowService> logger)
    {
        _workflowRepository = workflowRepository;
        _stepRepository = stepRepository;
        _logger = logger;
    }

    public async Task<WorkflowResponseDto> CreateWorkflowAsync(CreateWorkflowDto dto)
    {
        try
        {
            ValidateWorkflowSteps(dto.Steps);

            var workflow = new Workflow
            {
                Name = dto.Name,
                Description = dto.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _workflowRepository.AddAsync(workflow);
            await _workflowRepository.SaveChangesAsync();

            // Add steps
            int order = 1;
            var steps = new List<WorkflowStep>();
            foreach (var stepDto in dto.Steps)
            {
                var step = new WorkflowStep
                {
                    WorkflowId = workflow.Id,
                    StepName = stepDto.StepName,
                    AssignedTo = stepDto.AssignedTo,
                    ActionType = stepDto.ActionType,
                    NextStep = stepDto.NextStep,
                    RequiresValidation = stepDto.RequiresValidation,
                    ValidationEndpoint = stepDto.ValidationEndpoint,
                    StepOrder = order++
                };
                steps.Add(step);
            }

            await _stepRepository.AddRangeAsync(steps);
            await _stepRepository.SaveChangesAsync();

            _logger.LogInformation("Workflow created: {WorkflowId} - {WorkflowName}", workflow.Id, workflow.Name);

            return await GetWorkflowByIdAsync(workflow.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating workflow");
            throw;
        }
    }

    public async Task<WorkflowResponseDto> GetWorkflowByIdAsync(int id)
    {
        var workflow = await _workflowRepository.GetWorkflowWithStepsAsync(id);

        if (workflow == null)
            return null;

        return MapToWorkflowResponse(workflow);
    }

    public async Task<List<WorkflowResponseDto>> GetAllWorkflowsAsync()
    {
        var workflows = await _workflowRepository.GetAllWorkflowsWithStepsAsync();
        return workflows.Select(MapToWorkflowResponse).ToList();
    }

    public async Task<WorkflowResponseDto> UpdateWorkflowAsync(int id, UpdateWorkflowDto dto)
    {
        try
        {
            var workflow = await _workflowRepository.GetWorkflowWithStepsAsync(id);

            if (workflow == null)
                return null;

            workflow.Name = dto.Name;
            workflow.Description = dto.Description;
            workflow.UpdatedAt = DateTime.UtcNow;

            _workflowRepository.Update(workflow);

            if (dto.Steps != null && dto.Steps.Any())
            {
                ValidateWorkflowSteps(dto.Steps);

                // Remove existing steps
                var existingSteps = await _stepRepository.GetStepsByWorkflowIdAsync(id);
                _stepRepository.RemoveRange(existingSteps);

                // Add new steps
                int order = 1;
                var newSteps = new List<WorkflowStep>();
                foreach (var stepDto in dto.Steps)
                {
                    var step = new WorkflowStep
                    {
                        WorkflowId = id,
                        StepName = stepDto.StepName,
                        AssignedTo = stepDto.AssignedTo,
                        ActionType = stepDto.ActionType,
                        NextStep = stepDto.NextStep,
                        RequiresValidation = stepDto.RequiresValidation,
                        ValidationEndpoint = stepDto.ValidationEndpoint,
                        StepOrder = order++
                    };
                    newSteps.Add(step);
                }

                await _stepRepository.AddRangeAsync(newSteps);
            }

            await _workflowRepository.SaveChangesAsync();

            _logger.LogInformation("Workflow updated: {WorkflowId}", id);

            return await GetWorkflowByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating workflow {WorkflowId}", id);
            throw;
        }
    }

    public async Task<bool> DeleteWorkflowAsync(int id)
    {
        try
        {
            var workflow = await _workflowRepository.GetByIdAsync(id);

            if (workflow == null)
                return false;

            var hasActiveProcesses = await _workflowRepository.HasActiveProcessesAsync(id);

            if (hasActiveProcesses)
            {
                throw new InvalidOperationException(
                    "Cannot delete workflow with active processes. Complete or cancel them first.");
            }

            _workflowRepository.Remove(workflow);
            await _workflowRepository.SaveChangesAsync();

            _logger.LogInformation("Workflow deleted: {WorkflowId}", id);

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting workflow {WorkflowId}", id);
            throw;
        }
    }

    private void ValidateWorkflowSteps(List<CreateWorkflowStepDto> steps)
    {
        if (steps == null || !steps.Any())
            throw new ArgumentException("Workflow must have at least one step");

        var duplicateSteps = steps
            .GroupBy(s => s.StepName)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateSteps.Any())
            throw new ArgumentException($"Duplicate step names found: {string.Join(", ", duplicateSteps)}");

        var stepNames = steps.Select(s => s.StepName).ToHashSet();
        foreach (var step in steps)
        {
            if (!string.IsNullOrEmpty(step.NextStep) &&
                step.NextStep != "Completed" &&
                !stepNames.Contains(step.NextStep))
            {
                throw new ArgumentException(
                    $"Step '{step.StepName}' references non-existent next step: '{step.NextStep}'");
            }
        }

        foreach (var step in steps)
        {
            if (step.RequiresValidation &&
                !string.IsNullOrWhiteSpace(step.ValidationEndpoint) &&
                !Uri.IsWellFormedUriString(step.ValidationEndpoint, UriKind.Absolute))
            {
                throw new ArgumentException(
                    $"Invalid validation endpoint URL for step '{step.StepName}'");
            }
        }
    }

    private WorkflowResponseDto MapToWorkflowResponse(Workflow workflow)
    {
        return new WorkflowResponseDto
        {
            Id = workflow.Id,
            Name = workflow.Name,
            Description = workflow.Description,
            CreatedAt = workflow.CreatedAt,
            UpdatedAt = workflow.UpdatedAt,
            Steps = workflow.Steps
                .OrderBy(s => s.StepOrder)
                .Select(s => new WorkflowStepResponseDto
                {
                    Id = s.Id,
                    StepName = s.StepName,
                    AssignedTo = s.AssignedTo,
                    ActionType = s.ActionType,
                    NextStep = s.NextStep,
                    RequiresValidation = s.RequiresValidation,
                    StepOrder = s.StepOrder
                })
                .ToList()
        };
    }
}