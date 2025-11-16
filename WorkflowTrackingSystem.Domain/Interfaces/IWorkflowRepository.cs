public interface IWorkflowRepository : IGenericRepository<Workflow>
{
    Task<Workflow> GetWorkflowWithStepsAsync(int id);
    Task<IEnumerable<Workflow>> GetAllWorkflowsWithStepsAsync();
    Task<bool> HasActiveProcessesAsync(int workflowId);
}
