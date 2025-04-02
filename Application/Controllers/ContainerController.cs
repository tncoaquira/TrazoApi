using Microsoft.AspNetCore.Mvc;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Application.Dtos.Container;

namespace TrazoApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContainerController(IContainerService ContainerService) : ControllerBase
    {
        private readonly IContainerService _ContainerService = ContainerService;

        [HttpGet("{organizationId}/all")]
        public async Task<IActionResult> GetContainerByOrganizationId([FromQuery] PaginationQueryDto paginationQueryDto, [FromRoute] int organizationId)
        {
            try
            {
                return Ok(await _ContainerService.GetContainersByOrganizationId(paginationQueryDto, organizationId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetContainerById( [FromRoute] int id)
        {
            try
            {
                return Ok(await _ContainerService.GetContainerFieldsById(id));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ContainerToCreateDto ContainerToCreateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _ContainerService.AddContainer(ContainerToCreateDto, userId);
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
        public async Task<IActionResult> Update([FromBody] ContainerToUpdateDto ContainerToUpdateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _ContainerService.UpdateContainer(ContainerToUpdateDto, userId);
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
                await _ContainerService.DeleteContainer(id, userId);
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