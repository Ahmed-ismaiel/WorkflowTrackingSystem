public interface IProcessRepository : IGenericRepository<Process>
{
    Task<Process> GetProcessWithDetailsAsync(int id);
    Task<IEnumerable<Process>> GetProcessesWithFiltersAsync(
        int? workflowId,
        string status,
        string assignedTo);
    Task<IEnumerable<Process>> GetActiveProcessesByWorkflowAsync(int workflowId);
}