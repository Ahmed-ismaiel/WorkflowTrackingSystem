using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WorkflowTrackingSystem.Infrastructure.Data;

namespace WorkflowTrackingSystem.Infrastructure.Repositories
{
    public class WorkflowRepository : GenericRepository<Workflow>, IWorkflowRepository
    {
        public WorkflowRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Workflow> GetWorkflowWithStepsAsync(int id)
        {
            return await _dbSet
                .Include(w => w.Steps.OrderBy(s => s.StepOrder))
                .FirstOrDefaultAsync(w => w.Id == id);
        }

        public async Task<IEnumerable<Workflow>> GetAllWorkflowsWithStepsAsync()
        {
            return await _dbSet
                .Include(w => w.Steps.OrderBy(s => s.StepOrder))
                .OrderByDescending(w => w.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> HasActiveProcessesAsync(int workflowId)
        {
            return await _context.Processes
                .AnyAsync(p => p.WorkflowId == workflowId && p.Status == "Active");
        }
    }
    
}
