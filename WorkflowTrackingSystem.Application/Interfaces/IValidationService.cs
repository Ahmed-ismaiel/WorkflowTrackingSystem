public interface IValidationService
{
    Task<ValidationResultDto> ValidateStepAsync(int processId, string stepName, string action, string performedBy);
}