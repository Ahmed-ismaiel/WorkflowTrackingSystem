public interface IProcessService
{
    Task<ProcessResponseDto> StartProcessAsync(StartProcessDto dto);
    Task<ProcessResponseDto> ExecuteStepAsync(ExecuteStepDto dto);
    Task<ProcessResponseDto> GetProcessByIdAsync(int id);
    Task<List<ProcessResponseDto>> GetProcessesAsync(int? workflowId, string status, string assignedTo);
}