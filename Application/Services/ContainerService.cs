using AutoMapper;
using TrazoApi.Application.Dtos.Container;
using TrazoApi.Application.Dtos.Node;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Data;

namespace TrazoApi.Application.Services
{
    public class ContainerService(
        IMapper mapper,
    IContainerRepository ContainerRepo,
     INodeRepository nodoRepo,
     DataContext context
     ) : IContainerService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IContainerRepository _ContainerRepo = ContainerRepo;
        private readonly INodeRepository _nodoRepo = nodoRepo;
        private readonly DataContext _context = context;


        public async Task AddContainer(ContainerToCreateDto ContainerToCreateDto, int userActionId)
        {
            //TODO: Validar que organizacion exista
            if (ContainerToCreateDto.ParentContainerId != null)
            {
                var parentContainer = await _ContainerRepo.GetContainerById(ContainerToCreateDto.ParentContainerId.Value)
                 ?? throw new KeyNotFoundException("Contenerdor padre no encontrada");
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var Container = _mapper.Map<Container>(ContainerToCreateDto);
                Container.CreatedAt = DateTime.UtcNow;
                Container.CreatedById = userActionId;
                await _ContainerRepo.AddContainer(Container);

                if (ContainerToCreateDto.NodeId != null)
                {
                    var node = await _nodoRepo.GetNodeById(ContainerToCreateDto.NodeId.Value)
                    ?? throw new KeyNotFoundException("Nodo no encontrada");

                    node.ContainerId = Container.Id;
                    node.UpdatedAt = DateTime.UtcNow;
                    node.CreatedById = userActionId;

                    await _nodoRepo.UpdateNode(node);
                }
                await transaction.CommitAsync();
            }
            catch (KeyNotFoundException ex)
            {
                await transaction.RollbackAsync();
                throw new KeyNotFoundException(ex.Message);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception(
                    ex.Message);
            }
        }

        public async Task DeleteContainer(int id, int userActionId)
        {
            var objetExits = await _ContainerRepo.GetContainerById(id)
             ?? throw new KeyNotFoundException("Contenerdor no encontrada");

            objetExits.DeletedAt = DateTime.UtcNow;
            objetExits.DeletedById = userActionId;
            await _ContainerRepo.UpdateContainer(objetExits);
        }

        public async Task<object> GetContainerFieldsById(int id)
        {
            return await _ContainerRepo.GetContainerFieldsById(id);
        }

        public async Task<object> GetContainersByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {
            return await _ContainerRepo.GetContainersByOrganizationId(paginationQueryDto, organizationId);
        }

        public async Task UpdateContainer(ContainerToUpdateDto ContainerToUpdateDto, int userActionId)
        {
            var objetExits = await _ContainerRepo.GetContainerById(ContainerToUpdateDto.Id)
               ?? throw new KeyNotFoundException("Contenerdor no encontrada");

            if (ContainerToUpdateDto.ParentContainerId != null)
            {
                var parentContainer = await _ContainerRepo.GetContainerById(ContainerToUpdateDto.ParentContainerId.Value)
                 ?? throw new KeyNotFoundException("Contenerdor padre no encontrada");
            }

            _mapper.Map(ContainerToUpdateDto, objetExits);
            objetExits.UpdatedAt = DateTime.UtcNow;
            objetExits.CreatedById = userActionId;
            await _ContainerRepo.UpdateContainer(objetExits);
        }
    }
}