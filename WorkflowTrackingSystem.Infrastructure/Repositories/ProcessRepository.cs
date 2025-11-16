using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WorkflowTrackingSystem.Infrastructure.Data;

namespace WorkflowTrackingSystem.Infrastructure.Repositories
{
    public class ProcessRepository : GenericRepository<Process>, IProcessRepository
    {
        public ProcessRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Process> GetProcessWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(p => p.Workflow)
                    .ThenInclude(w => w.Steps)
                .Include(p => p.ProcessSteps.OrderBy(ps => ps.Id))
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Process>> GetProcessesWithFiltersAsync(
            int? workflowId,
            string status,
            string assignedTo)
        {
            var query = _dbSet
                .Include(p => p.Workflow)
                .Include(p => p.ProcessSteps)
                .AsQueryable();

            if (workflowId.HasValue)
            {
                query = query.Where(p => p.WorkflowId == workflowId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.Status.ToLower() == status.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(assignedTo))
            {
                query = query.Where(p => p.ProcessSteps
                    .Any(ps => ps.AssignedTo.ToLower() == assignedTo.ToLower() &&
                               ps.Status == "Pending"));
            }

            return await query
                .OrderByDescending(p => p.StartedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Process>> GetActiveProcessesByWorkflowAsync(int workflowId)
        {
            return await _dbSet
                .Include(p => p.ProcessSteps)
                .Where(p => p.WorkflowId == workflowId && p.Status == "Active")
                .ToListAsync();
        }
    }
}
