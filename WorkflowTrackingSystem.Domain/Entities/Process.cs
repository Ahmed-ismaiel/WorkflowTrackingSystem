public class Process
{
    public int Id { get; set; }
    public int WorkflowId { get; set; }
    public string Initiator { get; set; }
    public string Status { get; set; }
    public string CurrentStep { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public virtual Workflow Workflow { get; set; }
    public virtual ICollection<ProcessStep> ProcessSteps { get; set; }

    public Process()
    {
        ProcessSteps = new List<ProcessStep>();
        StartedAt = DateTime.UtcNow;
        Status = "Active";
    }
}