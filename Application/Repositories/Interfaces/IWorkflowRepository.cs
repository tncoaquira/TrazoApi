using TrazoApi.Application.Dtos.Workflow;
using TrazoApi.Application.Models;
using TrazoApi.Common.Dtos;

namespace TrazoApi.Application.Repositories.Interfaces
{
    public interface IWorkflowRepository
    {
        Task<object> GetWorkflowsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId);
        Task<WorkflowToListDto> GetWorkflowDetailById(int Id);
        Task<Workflow> GetWorkflowById(int Id);
        Task AddWorkflow(Workflow workflow);
        Task UpdateWorkflow(Workflow workflow);
    }   
}