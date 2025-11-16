using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkflowTrackingSystem.Application.DTOs.Common;

namespace WorkflowTrackingSystem.API.Controllers
{
    [ApiController]
    [Route("v1/workflows")]
    [Produces("application/json")]
    public class WorkflowsController : ControllerBase
    {
        private readonly IWorkflowService _workflowService;
        private readonly ILogger<WorkflowsController> _logger;

        public WorkflowsController(
            IWorkflowService workflowService,
            ILogger<WorkflowsController> logger)
        {
            _workflowService = workflowService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<WorkflowResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> CreateWorkflow([FromBody] CreateWorkflowDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            errors.Add(error.ErrorMessage);
                        }
                    }
                    return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
                }

                var workflow = await _workflowService.CreateWorkflowAsync(dto);

                return CreatedAtAction(
                    nameof(GetWorkflow),
                    new { id = workflow.Id },
                    ApiResponse<WorkflowResponseDto>.SuccessResponse(
                        workflow,
                        "Workflow created successfully"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error creating workflow");
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating workflow");
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while creating the workflow"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetWorkflow(int id)
        {
            try
            {
                var workflow = await _workflowService.GetWorkflowByIdAsync(id);

                if (workflow == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse(
                        $"Workflow with ID {id} not found"));
                }

                return Ok(ApiResponse<WorkflowResponseDto>.SuccessResponse(workflow));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving workflow {WorkflowId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while retrieving the workflow"));
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<WorkflowResponseDto>>), 200)]
        public async Task<IActionResult> GetAllWorkflows()
        {
            try
            {
                var workflows = await _workflowService.GetAllWorkflowsAsync();

                return Ok(ApiResponse<List<WorkflowResponseDto>>.SuccessResponse(
                    workflows,
                    $"Retrieved {workflows.Count} workflow(s)"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving workflows");
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while retrieving workflows"));
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> UpdateWorkflow(int id, [FromBody] UpdateWorkflowDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = new List<string>();
                    foreach (var state in ModelState)
                    {
                        foreach (var error in state.Value.Errors)
                        {
                            errors.Add(error.ErrorMessage);
                        }
                    }
                    return BadRequest(ApiResponse<object>.ErrorResponse("Validation failed", errors));
                }

                var workflow = await _workflowService.UpdateWorkflowAsync(id, dto);

                if (workflow == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse(
                        $"Workflow with ID {id} not found"));
                }

                return Ok(ApiResponse<WorkflowResponseDto>.SuccessResponse(
                    workflow,
                    "Workflow updated successfully"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error updating workflow {WorkflowId}", id);
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating workflow {WorkflowId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while updating the workflow"));
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> DeleteWorkflow(int id)
        {
            try
            {
                var result = await _workflowService.DeleteWorkflowAsync(id);

                if (!result)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse(
                        $"Workflow with ID {id} not found"));
                }

                return Ok(ApiResponse<object>.SuccessResponse(
                    null,
                    "Workflow deleted successfully"));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Cannot delete workflow {WorkflowId}", id);
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting workflow {WorkflowId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while deleting the workflow"));
            }
        }
    }

    
}
