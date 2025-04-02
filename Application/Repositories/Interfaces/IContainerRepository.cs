using TrazoApi.Application.Models;
using TrazoApi.Common.Dtos;
namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface IContainerRepository
    {
        Task<object> GetContainersByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId);
        Task<object> GetContainerFieldsById(int ContainerId);
        Task<Container> GetContainerById(int Id);
        Task AddContainer(Container Container);
        Task UpdateContainer(Container Container);
    }
}