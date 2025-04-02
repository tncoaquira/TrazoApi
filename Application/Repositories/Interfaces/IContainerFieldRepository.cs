using TrazoApi.Application.Models;

namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface IContainerFieldRepository
    {
        Task AddContainerField(ContainerField ContainerField);
        Task UpdateContainerField(ContainerField ContainerField);
        Task DeleteContainerField(ContainerField ContainerField);
    }
}