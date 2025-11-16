using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkflowTrackingSystem.Application.DTOs.Common;

namespace WorkflowTrackingSystem.API.Controllers
{
    [ApiController]
    [Route("v1/processes")]
    [Produces("application/json")]
    public class ProcessesController : ControllerBase
    {
        private readonly IProcessService _processService;
        private readonly ILogger<ProcessesController> _logger;

        public ProcessesController(
            IProcessService processService,
            ILogger<ProcessesController> logger)
        {
            _processService = processService;
            _logger = logger;
        }

        [HttpPost("start")]
        [ProducesResponseType(typeof(ApiResponse<ProcessResponseDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> StartProcess([FromBody] StartProcessDto dto)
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

                var process = await _processService.StartProcessAsync(dto);

                return CreatedAtAction(
                    nameof(GetProcess),
                    new { id = process.Id },
                    ApiResponse<ProcessResponseDto>.SuccessResponse(
                        process,
                        "Process started successfully"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error starting process");
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation starting process");
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error starting process");
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while starting the process"));
            }
        }

        [HttpPost("execute")]
        [ProducesResponseType(typeof(ApiResponse<ProcessResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> ExecuteStep([FromBody] ExecuteStepDto dto)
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

                var process = await _processService.ExecuteStepAsync(dto);

                return Ok(ApiResponse<ProcessResponseDto>.SuccessResponse(
                    process,
                    "Step executed successfully"));
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error executing step");
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation executing step");
                return BadRequest(ApiResponse<object>.ErrorResponse(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing step");
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while executing the step"));
            }
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ProcessResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public async Task<IActionResult> GetProcess(int id)
        {
            try
            {
                var process = await _processService.GetProcessByIdAsync(id);

                if (process == null)
                {
                    return NotFound(ApiResponse<object>.ErrorResponse(
                        $"Process with ID {id} not found"));
                }

                return Ok(ApiResponse<ProcessResponseDto>.SuccessResponse(process));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving process {ProcessId}", id);
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while retrieving the process"));
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<ProcessResponseDto>>), 200)]
        public async Task<IActionResult> GetProcesses(
            [FromQuery] int? workflowId,
            [FromQuery] string status,
            [FromQuery] string assignedTo)
        {
            try
            {
                var processes = await _processService.GetProcessesAsync(
                    workflowId,
                    status,
                    assignedTo);

                var message = BuildFilterMessage(workflowId, status, assignedTo, processes.Count);

                return Ok(ApiResponse<List<ProcessResponseDto>>.SuccessResponse(
                    processes,
                    message));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving processes");
                return StatusCode(500, ApiResponse<object>.ErrorResponse(
                    "An error occurred while retrieving processes"));
            }
        }

        private string BuildFilterMessage(int? workflowId, string status, string assignedTo, int count)
        {
            var filters = new List<string>();

            if (workflowId.HasValue)
                filters.Add($"workflow ID {workflowId}");

            if (!string.IsNullOrWhiteSpace(status))
                filters.Add($"status '{status}'");

            if (!string.IsNullOrWhiteSpace(assignedTo))
                filters.Add($"assigned to '{assignedTo}'");

            var filterText = filters.Count > 0
                ? $" with filters: {string.Join(", ", filters)}"
                : "";

            return $"Retrieved {count} process(es){filterText}";
        }
    }
}
