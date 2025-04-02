using AutoMapper;
using TrazoApi.Application.Dtos.Field;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Data;

namespace TrazoApi.Application.Services
{
    public class FieldService(
        IMapper mapper,
        IFieldRepository FieldRepo,
        IContainerRepository ContainerRepository,
        IContainerFieldRepository ContainerFieldRepo,
        DataContext context) : IFieldService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IFieldRepository _FieldRepo = FieldRepo;
        private readonly IContainerRepository _ContainerRepo = ContainerRepository;
        private readonly IContainerFieldRepository _ContainerFieldRepo = ContainerFieldRepo;
        private readonly DataContext _context = context;
        public async Task AddField(FieldToCreateDto FieldToCreateDto, int userActionId)
        {
            //TODO: validar que organizacion exista
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var field = _mapper.Map<Field>(FieldToCreateDto);
                field.CreatedById = userActionId;
                field.CreatedAt = DateTime.UtcNow;
                await _FieldRepo.AddField(field);

                if (FieldToCreateDto.ContainerId != null)
                {
                    var Container = await _ContainerRepo.GetContainerById(FieldToCreateDto.ContainerId.Value)
                    ?? throw new KeyNotFoundException("Containerulario no encontrada");
                    var ContainerField = new ContainerField
                    {
                        ContainerId = Container.Id,
                        FieldId = field.Id,
                        CreatedById = userActionId,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _ContainerFieldRepo.AddContainerField(ContainerField);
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

        public async Task DeleteField(int id, int userActionId)
        {
            var objetExits = await _FieldRepo.GetFieldById(id)
             ?? throw new KeyNotFoundException("Flujo no encontrada");

            objetExits.DeletedAt = DateTime.UtcNow;
            objetExits.DeletedById = userActionId;
            await _FieldRepo.UpdateField(objetExits);
        }

        public async Task<object> GetFieldsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {
            return await _FieldRepo.GetFieldsByOrganizationId(paginationQueryDto, organizationId);
        }

        public async Task UpdateField(FieldToUpdateDto FieldToUpdateDto, int userActionId)
        {
            //TODO: validar que organizacion exista
            var objetExits = await _FieldRepo.GetFieldById(FieldToUpdateDto.Id)
               ?? throw new KeyNotFoundException("Flujo no encontrada");

            _mapper.Map(FieldToUpdateDto, objetExits);
            objetExits.UpdatedAt = DateTime.UtcNow;
            objetExits.CreatedById = userActionId;

            await _FieldRepo.UpdateField(objetExits);
        }
    }
}