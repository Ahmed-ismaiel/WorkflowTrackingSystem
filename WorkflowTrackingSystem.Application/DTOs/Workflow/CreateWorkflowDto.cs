using System.ComponentModel.DataAnnotations;

public class CreateWorkflowDto
{
    [Required(ErrorMessage = "Workflow name is required")]
    [MaxLength(200)]
    public string Name { get; set; }

    [MaxLength(1000)]
    public string Description { get; set; }

    [Required(ErrorMessage = "At least one step is required")]
    [MinLength(1, ErrorMessage = "Workflow must have at least one step")]
    public List<CreateWorkflowStepDto> Steps { get; set; }
}
