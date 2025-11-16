public class WorkflowStepResponseDto
{
    public int Id { get; set; }
    public string StepName { get; set; }
    public string AssignedTo { get; set; }
    public string ActionType { get; set; }
    public string NextStep { get; set; }
    public bool RequiresValidation { get; set; }
    public int StepOrder { get; set; }
}