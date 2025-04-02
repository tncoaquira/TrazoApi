using AutoMapper;
using TrazoApi.Application.Dtos.Workflow;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Application.Services.Interfaces;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Services
{
    public class WorkflowService(IMapper mapper, IWorkflowRepository workflowRepo) : IWorkflowService
    {
        private readonly IMapper _mapper = mapper;
        private readonly IWorkflowRepository _workflowRepo = workflowRepo;

        public async Task AddWorkflow(WorkflowToCreateDto workflowToCreateDto, int userActionId)
        {
            var dataMap = _mapper.Map<Workflow>(workflowToCreateDto);
            dataMap.CreatedAt = DateTime.UtcNow;
            dataMap.CreatedById = userActionId;
            await _workflowRepo.AddWorkflow(dataMap);
        }

        public async Task DeleteWorkflow(int id, int userActionId)
        {
            var objetExits = await _workflowRepo.GetWorkflowById(id)
             ?? throw new KeyNotFoundException("Flujo no encontrada");

            objetExits.DeletedAt = DateTime.UtcNow;
            objetExits.DeletedById = userActionId;
            await _workflowRepo.UpdateWorkflow(objetExits);
        }

        public async Task<object> GetWorkflowsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {
            return await _workflowRepo.GetWorkflowsByOrganizationId(paginationQueryDto, organizationId);
        }
         public async Task<WorkflowToListDto> GetWorkflowDetailById(int id)
        {
            return await _workflowRepo.GetWorkflowDetailById(id);
        }

        public async Task UpdateWorkflow(WorkflowToUpdateDto workflowToUpdateDto, int userActionId)
        {
            var objetExits = await _workflowRepo.GetWorkflowById(workflowToUpdateDto.Id)
               ?? throw new KeyNotFoundException("Flujo no encontrada");
            _mapper.Map(workflowToUpdateDto, objetExits);
            objetExits.UpdatedAt = DateTime.UtcNow;
            objetExits.CreatedById = userActionId;
            await _workflowRepo.UpdateWorkflow(objetExits);
        }
    }
}