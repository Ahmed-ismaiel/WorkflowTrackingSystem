using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;

using System.Text.Json;

namespace WorkflowTrackingSystem.Application.Services
{
    public class ValidationService : IValidationService
    {
        private readonly IProcessRepository _processRepository;
        private readonly IValidationLogRepository _validationLogRepository;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ValidationService> _logger;

        public ValidationService(
            IProcessRepository processRepository,
            IValidationLogRepository validationLogRepository,
            IHttpClientFactory httpClientFactory,
            ILogger<ValidationService> logger)
        {
            _processRepository = processRepository;
            _validationLogRepository = validationLogRepository;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<ValidationResultDto> ValidateStepAsync(
            int processId, string stepName, string action, string performedBy)
        {
            try
            {
                var process = await _processRepository.GetProcessWithDetailsAsync(processId);

                if (process == null)
                    return new ValidationResultDto { IsValid = false, Message = "Process not found" };

                var workflowStep = process.Workflow.Steps.FirstOrDefault(s => s.StepName == stepName);

                if (workflowStep == null)
                    return new ValidationResultDto { IsValid = false, Message = $"Step '{stepName}' not found in workflow" };

                if (!workflowStep.RequiresValidation)
                    return new ValidationResultDto { IsValid = true, Message = "No validation required for this step" };

                var validationResult = await PerformExternalValidation(
                    workflowStep.ValidationEndpoint, processId, stepName, action, performedBy);

                await LogValidation(processId, stepName, validationResult, workflowStep.ValidationEndpoint);

                return validationResult;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during validation for process {ProcessId}, step {StepName}",
                    processId, stepName);

                var errorResult = new ValidationResultDto
                {
                    IsValid = false,
                    Message = $"Validation error: {ex.Message}"
                };

                await LogValidation(processId, stepName, errorResult, null, ex.Message);
                return errorResult;
            }
        }

        private async Task<ValidationResultDto> PerformExternalValidation(
            string validationEndpoint, int processId, string stepName, string action, string performedBy)
        {
            if (string.IsNullOrWhiteSpace(validationEndpoint))
                return await SimulateInternalValidation(processId, stepName, action);

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var validationRequest = new
                {
                    processId,
                    stepName,
                    action,
                    performedBy,
                    timestamp = DateTime.UtcNow
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(validationRequest),
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync(validationEndpoint, content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<ValidationResultDto>(
                        responseContent,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    return result ?? new ValidationResultDto
                    {
                        IsValid = true,
                        Message = "External validation passed"
                    };
                }
                else
                {
                    _logger.LogWarning("External validation failed with status {StatusCode}: {Response}",
                        response.StatusCode, responseContent);

                    return new ValidationResultDto
                    {
                        IsValid = false,
                        Message = $"External validation failed: {response.StatusCode}"
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling validation endpoint {Endpoint}", validationEndpoint);
                return new ValidationResultDto
                {
                    IsValid = false,
                    Message = $"Validation error: {ex.Message}"
                };
            }
        }

        private async Task<ValidationResultDto> SimulateInternalValidation(
            int processId, string stepName, string action)
        {
            await Task.Delay(100);

            if (stepName.Contains("Finance", StringComparison.OrdinalIgnoreCase))
            {
                var random = new Random();
                var isApproved = random.Next(100) > 20;

                return new ValidationResultDto
                {
                    IsValid = isApproved,
                    Message = isApproved
                        ? "Finance validation passed: Budget approved"
                        : "Finance validation failed: Insufficient budget",
                    Data = new Dictionary<string, object>
                    {
                        { "budgetCheck", isApproved },
                        { "validatedAt", DateTime.UtcNow }
                    }
                };
            }

            if (stepName.Contains("Manager", StringComparison.OrdinalIgnoreCase))
            {
                return new ValidationResultDto
                {
                    IsValid = true,
                    Message = "Manager authorization verified",
                    Data = new Dictionary<string, object>
                    {
                        { "managerLevel", "Senior" },
                        { "validatedAt", DateTime.UtcNow }
                    }
                };
            }

            return new ValidationResultDto
            {
                IsValid = true,
                Message = "Internal validation passed"
            };
        }

        private async Task LogValidation(
            int processId, string stepName, ValidationResultDto validationResult,
            string validationEndpoint, string errorMessage = null)
        {
            try
            {
                var log = new ValidationLog
                {
                    ProcessId = processId,
                    StepName = stepName,
                    ValidationPassed = validationResult.IsValid,
                    ValidationResponse = JsonSerializer.Serialize(validationResult),
                    ValidationEndpoint = validationEndpoint,
                    ValidatedAt = DateTime.UtcNow,
                    ErrorMessage = errorMessage
                };

                await _validationLogRepository.AddAsync(log);
                await _validationLogRepository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to log validation for process {ProcessId}", processId);
            }
        }
    }
}
