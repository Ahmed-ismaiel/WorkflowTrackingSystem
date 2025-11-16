public interface IProcessStepRepository : IGenericRepository<ProcessStep>
{
    Task<IEnumerable<ProcessStep>> GetStepsByProcessIdAsync(int processId);
    Task<ProcessStep> GetPendingStepAsync(int processId, string stepName);
}