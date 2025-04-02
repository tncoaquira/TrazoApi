using TrazoApi.Application.Dtos.Connection;

namespace TrazoApi.Application.Services.Interfaces
{
    public interface IConnectionService
    {
        Task AddConnection(ConnectionToCreateDto ConnectionToCreateDto, int userActionId);
        Task UpdateConnection(ConnectionToUpdateDto ConnectionToUpdateDto, int userActionId);
        Task DeleteConnection(int id);
    }
}