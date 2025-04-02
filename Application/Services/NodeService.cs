using AutoMapper;
using TrazoApi.Application.Dtos.Node;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services.Interfaces;

namespace TrazoApi.Application.Services
{
    public class NodeService(IMapper mapper, INodeRepository NodeRepo,IContainerRepository ContainerRepo) : INodeService
    {
        private readonly IMapper _mapper = mapper;
        private readonly INodeRepository _nodeRepo = NodeRepo;
        private readonly IContainerRepository _ContainerRepo=ContainerRepo;

        public async Task AddNode(NodeToCreateDto NodeToCreateDto, int userActionId)
        {
            var dataMap = _mapper.Map<Node>(NodeToCreateDto);
            dataMap.CreatedAt = DateTime.UtcNow;
            dataMap.CreatedById = userActionId;
            await _nodeRepo.AddNode(dataMap);
        }

        public async Task DeleteNode(int id)
        {
            var objetExits = await _nodeRepo.GetNodeById(id)
             ?? throw new KeyNotFoundException("Nodo no encontrada");
            await _nodeRepo.DeleteNode(objetExits);
        }
        public async Task UpdateNode(NodeToUpdateDto NodeToUpdateDto, int userActionId)
        {
            if(NodeToUpdateDto.ContainerId!=null){
                if (await _ContainerRepo.GetContainerById(NodeToUpdateDto.ContainerId.Value) == null)
                {
                    throw new KeyNotFoundException("Containerulario no encontrada");
                }
            }
            var objetExits = await _nodeRepo.GetNodeById(NodeToUpdateDto.Id)
               ?? throw new KeyNotFoundException("Nodo no encontrada");
            _mapper.Map(NodeToUpdateDto, objetExits);
            objetExits.UpdatedAt = DateTime.UtcNow;
            objetExits.CreatedById = userActionId;
            await _nodeRepo.UpdateNode(objetExits);
        }
    }
}