using Microsoft.AspNetCore.Mvc;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Application.Dtos.Node;

namespace TrazoApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NodeController(INodeService NodeService) : ControllerBase
    {
        private readonly INodeService _nodeRepo = NodeService;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] NodeToCreateDto NodeToCreateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _nodeRepo.AddNode(NodeToCreateDto, userId);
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
        public async Task<IActionResult> Update([FromBody] NodeToUpdateDto NodeToUpdateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _nodeRepo.UpdateNode(NodeToUpdateDto, userId);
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
                await _nodeRepo.DeleteNode(id);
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