using Microsoft.AspNetCore.Mvc;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Application.Dtos.Connection;

namespace TrazoApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConnectionController(IConnectionService connectionService) : ControllerBase
    {
        private readonly IConnectionService _connectionService = connectionService;

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] ConnectionToCreateDto ConnectionToCreateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _connectionService.AddConnection(ConnectionToCreateDto, userId);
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
        public async Task<IActionResult> Update([FromBody] ConnectionToUpdateDto ConnectionToUpdateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _connectionService.UpdateConnection(ConnectionToUpdateDto, userId);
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
                await _connectionService.DeleteConnection(id);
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