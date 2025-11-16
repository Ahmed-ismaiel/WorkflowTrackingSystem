using System.ComponentModel.DataAnnotations;

public class ExecuteStepDto
{
    [Required(ErrorMessage = "Process ID is required")]
    public int ProcessId { get; set; }

    [Required(ErrorMessage = "Step name is required")]
    [MaxLength(200)]
    public string StepName { get; set; }

    [Required(ErrorMessage = "Performed by field is required")]
    [MaxLength(100)]
    public string PerformedBy { get; set; }

    [Required(ErrorMessage = "Action is required")]
    [MaxLength(50)]
    public string Action { get; set; }

    [MaxLength(1000)]
    public string Comments { get; set; }
}
