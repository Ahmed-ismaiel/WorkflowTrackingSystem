using System.ComponentModel.DataAnnotations;

public class CreateWorkflowStepDto
{
    [Required(ErrorMessage = "Step name is required")]
    [MaxLength(200)]
    public string StepName { get; set; }

    [Required(ErrorMessage = "Assigned to field is required")]
    [MaxLength(100)]
    public string AssignedTo { get; set; }

    [Required(ErrorMessage = "Action type is required")]
    [MaxLength(50)]
    public string ActionType { get; set; }

    [MaxLength(200)]
    public string NextStep { get; set; }

    public bool RequiresValidation { get; set; } = false;

    [MaxLength(500)]
    public string ValidationEndpoint { get; set; }
}