public interface IValidationLogRepository : IGenericRepository<ValidationLog>
{
    Task<IEnumerable<ValidationLog>> GetLogsByProcessIdAsync(int processId);
    Task<IEnumerable<ValidationLog>> GetRecentLogsAsync(int count);
}