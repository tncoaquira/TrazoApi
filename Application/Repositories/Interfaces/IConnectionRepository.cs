using TrazoApi.Application.Models;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface IConnectionRepository
    {
        Task<Connection> GetConnectionById(int Id);
        Task AddConnection(Connection Connection);
        Task UpdateConnection(Connection Connection);
        Task DeleteConnection(Connection Connection);
    }
}