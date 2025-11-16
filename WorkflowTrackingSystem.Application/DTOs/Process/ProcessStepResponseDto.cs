public class ProcessStepResponseDto
{
    public int Id { get; set; }
    public string StepName { get; set; }
    public string AssignedTo { get; set; }
    public string Status { get; set; }
    public string PerformedBy { get; set; }
    public string Action { get; set; }
    public DateTime? ExecutedAt { get; set; }
    public string Comments { get; set; }
    public bool ValidationRequired { get; set; }
    public bool ValidationPassed { get; set; }
    public string ValidationMessage { get; set; }
}