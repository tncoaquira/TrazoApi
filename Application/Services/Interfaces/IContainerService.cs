using TrazoApi.Application.Dtos.Container;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Services.Interfaces
{
    public interface IContainerService
    {
        Task<object> GetContainersByOrganizationId(PaginationQueryDto paginationQueryDto,int organizationId);
        Task<object> GetContainerFieldsById(int id);
        Task AddContainer(ContainerToCreateDto ContainerToCreateDto, int userActionId);
        Task UpdateContainer(ContainerToUpdateDto ContainerToUpdateDto, int userActionId);
        Task DeleteContainer(int id, int userActionId);
    }   
}