public interface IWorkflowStepRepository : IGenericRepository<WorkflowStep>
{
    Task<IEnumerable<WorkflowStep>> GetStepsByWorkflowIdAsync(int workflowId);
    Task<WorkflowStep> GetStepByNameAsync(int workflowId, string stepName);
}