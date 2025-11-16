using System.ComponentModel.DataAnnotations;

public class StartProcessDto
{
    [Required(ErrorMessage = "Workflow ID is required")]
    public int WorkflowId { get; set; }

    [Required(ErrorMessage = "Initiator is required")]
    [MaxLength(100)]
    public string Initiator { get; set; }
}