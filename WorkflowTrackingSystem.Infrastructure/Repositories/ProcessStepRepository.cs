using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

using WorkflowTrackingSystem.Infrastructure.Data;

namespace WorkflowTrackingSystem.Infrastructure.Repositories
{
    public class ProcessStepRepository : GenericRepository<ProcessStep>, IProcessStepRepository
    {
        public ProcessStepRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ProcessStep>> GetStepsByProcessIdAsync(int processId)
        {
            return await _dbSet
                .Where(ps => ps.ProcessId == processId)
                .OrderBy(ps => ps.Id)
                .ToListAsync();
        }

        public async Task<ProcessStep> GetPendingStepAsync(int processId, string stepName)
        {
            return await _dbSet
                .FirstOrDefaultAsync(ps => ps.ProcessId == processId &&
                                          ps.StepName == stepName &&
                                          ps.Status == "Pending");
        }
    }
}
