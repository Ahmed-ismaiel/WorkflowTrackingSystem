using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text;
using WorkflowTrackingSystem.Infrastructure.Data;

namespace WorkflowTrackingSystem.Infrastructure.Repositories
{
    public class ValidationLogRepository : GenericRepository<ValidationLog>, IValidationLogRepository
    {
        public ValidationLogRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ValidationLog>> GetLogsByProcessIdAsync(int processId)
        {
            return await _dbSet
                .Where(vl => vl.ProcessId == processId)
                .OrderByDescending(vl => vl.ValidatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ValidationLog>> GetRecentLogsAsync(int count)
        {
            return await _dbSet
                .OrderByDescending(vl => vl.ValidatedAt)
                .Take(count)
                .ToListAsync();
        }
    }
}
