using TrazoApi.Application.Models;
using TrazoApi.Common.Dtos;
namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface IFieldRepository
    {
        Task<object> GetFieldsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId);
        Task<Field> GetFieldById(int Id);
        Task AddField(Field Field);
        Task UpdateField(Field Field);
    }
}