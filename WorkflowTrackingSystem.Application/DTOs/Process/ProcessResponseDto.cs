public class ProcessResponseDto
{
    public int Id { get; set; }
    public int WorkflowId { get; set; }
    public string WorkflowName { get; set; }
    public string Initiator { get; set; }
    public string Status { get; set; }
    public string CurrentStep { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public List<ProcessStepResponseDto> ProcessSteps { get; set; }
}