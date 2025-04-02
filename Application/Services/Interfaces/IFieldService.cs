using TrazoApi.Application.Dtos.Field;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Services.Interfaces
{
    public interface IFieldService
    {
        Task<object> GetFieldsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId);
        Task AddField(FieldToCreateDto FieldToCreateDto, int userActionId);
        Task UpdateField(FieldToUpdateDto FieldToUpdateDto, int userActionId);
        Task DeleteField(int id, int userActionId);
    }
}