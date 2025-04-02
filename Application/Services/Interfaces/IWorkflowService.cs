using TrazoApi.Application.Dtos.Workflow;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Services.Interfaces
{
    public interface IWorkflowService
    {
        Task<object> GetWorkflowsByOrganizationId(PaginationQueryDto paginationQueryDto,int organizationId);
        Task<WorkflowToListDto> GetWorkflowDetailById(int Id);
        Task AddWorkflow(WorkflowToCreateDto workflowToCreateDto, int userActionId);
        Task UpdateWorkflow(WorkflowToUpdateDto workflowToUpdateDto, int userActionId);
        Task DeleteWorkflow(int id, int userActionId);
    }   
}