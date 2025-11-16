using System.Diagnostics;

public class Workflow
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<WorkflowStep> Steps { get; set; }
    public virtual ICollection<Process> Processes { get; set; }

    public Workflow()
    {
        Steps = new List<WorkflowStep>();
        Processes = new List<Process>();
        CreatedAt = DateTime.UtcNow;
    }
}