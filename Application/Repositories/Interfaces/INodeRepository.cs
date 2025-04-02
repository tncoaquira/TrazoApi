using TrazoApi.Application.Models;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface INodeRepository
    {
        Task<Node> GetNodeById(int Id);
        Task AddNode(Node Node);
        Task UpdateNode(Node Node);
        Task DeleteNode(Node Node);
    }
}