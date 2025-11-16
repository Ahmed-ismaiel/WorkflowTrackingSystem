public interface IWorkflowService
{
    Task<WorkflowResponseDto> CreateWorkflowAsync(CreateWorkflowDto dto);
    Task<WorkflowResponseDto> GetWorkflowByIdAsync(int id);
    Task<List<WorkflowResponseDto>> GetAllWorkflowsAsync();
    Task<WorkflowResponseDto> UpdateWorkflowAsync(int id, UpdateWorkflowDto dto);
    Task<bool> DeleteWorkflowAsync(int id);
}