using AutoMapper;
using TrazoApi.Application.Dtos.Connection;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services.Interfaces;

namespace TrazoApi.Application.Services
{
    public class ConnectionService(IMapper mapper, IConnectionRepository ConnectionRepo, INodeRepository nodeRepo) : IConnectionService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IConnectionRepository _ConnectionRepo = ConnectionRepo;
        private readonly INodeRepository _nodeRepo = nodeRepo;

        public async Task AddConnection(ConnectionToCreateDto ConnectionToCreateDto, int userActionId)
        {
            var fromNode = _nodeRepo.GetNodeById(ConnectionToCreateDto.FromNodeId);
            var toNode = _nodeRepo.GetNodeById(ConnectionToCreateDto.ToNodeId);
            if (fromNode == null && toNode == null)
            {
                throw new KeyNotFoundException("Nodos no encontrados");
            }
            var dataMap = _mapper.Map<Connection>(ConnectionToCreateDto);
            dataMap.CreatedAt = DateTime.UtcNow;
            dataMap.CreatedById = userActionId;
            await _ConnectionRepo.AddConnection(dataMap);
        }

        public async Task DeleteConnection(int id)
        {
            var objetExits = await _ConnectionRepo.GetConnectionById(id)
             ?? throw new KeyNotFoundException("Conexion no encontrada");
            await _ConnectionRepo.DeleteConnection(objetExits);
        }
        public async Task UpdateConnection(ConnectionToUpdateDto ConnectionToUpdateDto, int userActionId)
        {
            var objetExits = await _ConnectionRepo.GetConnectionById(ConnectionToUpdateDto.Id)
               ?? throw new KeyNotFoundException("Conexion no encontrada");

            var fromNode = _nodeRepo.GetNodeById(ConnectionToUpdateDto.FromNodeId);
            var toNode = _nodeRepo.GetNodeById(ConnectionToUpdateDto.ToNodeId);
            if (fromNode == null && toNode == null)
            {
                throw new KeyNotFoundException("Nodos no encontrados");
            }
            _mapper.Map(ConnectionToUpdateDto, objetExits);
            objetExits.UpdatedAt = DateTime.UtcNow;
            objetExits.CreatedById = userActionId;
            await _ConnectionRepo.UpdateConnection(objetExits);
        }
    }
}