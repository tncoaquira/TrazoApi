using Microsoft.AspNetCore.Mvc;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Application.Dtos.Workflow;

namespace TrazoApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkflowController(IWorkflowService workflowService) : ControllerBase
    {
        private readonly IWorkflowService _workflowService = workflowService;

        [HttpGet("{organizationId}/all")]
        public async Task<IActionResult> GetWorkflowByHomeworId([FromQuery] PaginationQueryDto paginationQueryDto, [FromRoute] int organizationId)
        {
            try
            {
                return Ok(await _workflowService.GetWorkflowsByOrganizationId(paginationQueryDto, organizationId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{workflowId}")]
        public async Task<IActionResult> GetWorkflowDetailById([FromRoute] int workflowId)
        {
            try
            {
                return Ok(await _workflowService.GetWorkflowDetailById(workflowId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] WorkflowToCreateDto WorkflowToCreateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _workflowService.AddWorkflow(WorkflowToCreateDto, userId);
                return Ok();
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch]
        public async Task<IActionResult> Update([FromBody] WorkflowToUpdateDto WorkflowToUpdateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _workflowService.UpdateWorkflow(WorkflowToUpdateDto, userId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _workflowService.DeleteWorkflow(id, userId);
                return NoContent();
            }
            catch (KeyNotFoundException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}