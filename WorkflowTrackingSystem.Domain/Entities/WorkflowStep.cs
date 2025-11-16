public class WorkflowStep
{
    public int Id { get; set; }
    public int WorkflowId { get; set; }
    public string StepName { get; set; }
    public string AssignedTo { get; set; }
    public string ActionType { get; set; }
    public string NextStep { get; set; }
    public bool RequiresValidation { get; set; }
    public string ValidationEndpoint { get; set; }
    public int StepOrder { get; set; }

    public virtual Workflow Workflow { get; set; }
}
