using TrazoApi.Application.Dtos.Node;

namespace TrazoApi.Application.Services.Interfaces
{
    public interface INodeService
    {
        Task AddNode(NodeToCreateDto NodeToCreateDto, int userActionId);
        Task UpdateNode(NodeToUpdateDto NodeToUpdateDto, int userActionId);
        Task DeleteNode(int id);
    }   
}