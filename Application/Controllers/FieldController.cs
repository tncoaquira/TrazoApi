using Microsoft.AspNetCore.Mvc;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Application.Dtos.Field;

namespace TrazoApi.Application.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FieldController(IFieldService FieldService) : ControllerBase
    {
        private readonly IFieldService _fieldService = FieldService;

        [HttpGet("{organizationId}/all")]
        public async Task<IActionResult> GetFieldsByOrganizationId([FromQuery] PaginationQueryDto paginationQueryDto, [FromRoute] int organizationId)
        {
            try
            {
                return Ok(await _fieldService.GetFieldsByOrganizationId(paginationQueryDto, organizationId));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddField([FromBody] FieldToCreateDto FieldToCreateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _fieldService.AddField(FieldToCreateDto, userId);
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
        public async Task<IActionResult> UpdateField([FromBody] FieldToUpdateDto FieldToUpdateDto)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _fieldService.UpdateField(FieldToUpdateDto, userId);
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
        public async Task<IActionResult> DeleteField(int id)
        {
            try
            {
                var userId = 1;//TODO: obtener user
                await _fieldService.DeleteField(id, userId);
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