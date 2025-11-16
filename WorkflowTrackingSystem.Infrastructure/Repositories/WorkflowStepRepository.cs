using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WorkflowTrackingSystem.Infrastructure.Data;

namespace WorkflowTrackingSystem.Infrastructure.Repositories
{
    public class WorkflowStepRepository : GenericRepository<WorkflowStep>, IWorkflowStepRepository
    {
        public WorkflowStepRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<WorkflowStep>> GetStepsByWorkflowIdAsync(int workflowId)
        {
            return await _dbSet
                .Where(s => s.WorkflowId == workflowId)
                .OrderBy(s => s.StepOrder)
                .ToListAsync();
        }

        public async Task<WorkflowStep> GetStepByNameAsync(int workflowId, string stepName)
        {
            return await _dbSet
                .FirstOrDefaultAsync(s => s.WorkflowId == workflowId && s.StepName == stepName);
        }
    }

   

    
}
