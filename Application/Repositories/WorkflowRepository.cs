using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Dtos.Connection;
using TrazoApi.Application.Dtos.Node;
using TrazoApi.Application.Dtos.Workflow;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class WorkflowRepository(DataContext context) : IWorkflowRepository
    {
        private readonly DataContext _context = context;

        //TODO: implementar realizando las validaciones pertinentes
        private IQueryable<object> ApplySelect<T>(IQueryable<T> query, List<string> selectedFields)
        {
            if (selectedFields != null && selectedFields.Count != 0)
            {
                var selected = selectedFields
                    .Where(property => typeof(T).GetProperty(property) != null)
                    .ToList();

                if (selected.Count == 0)
                    return query.Cast<object>();

                var parameter = Expression.Parameter(typeof(T), "w");

                var bindings = selected.Select(property =>
                    Expression.Bind(
                        typeof(T).GetProperty(property),
                        Expression.Property(parameter, property)
                    )
                ).ToList();

                var body = Expression.New(typeof(object));

                var selector = Expression.Lambda<Func<T, object>>(body, parameter);
                return query.Select(selector);

            }

            return query.Cast<object>();
        }
        public async Task<object> GetWorkflowsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {

            IQueryable<Workflow> query = _context.Set<Workflow>().Where(x => x.OrganizationId == organizationId && x.DeletedAt == null);
            if (paginationQueryDto.Filter != null)
            {
                query = query.Where(w =>
                     w.Name.Contains(paginationQueryDto.Filter) ||
                     w.Description.Contains(paginationQueryDto.Filter));
            }

            if (paginationQueryDto.SortBy != null)
            {
                if (paginationQueryDto.SortDirection != null && paginationQueryDto.SortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase))
                {
                    //TODO: validar que el campo exista antes de consultar
                    query = query.OrderByDescending(w => EF.Property<object>(w, paginationQueryDto.SortBy));
                }
                else
                {
                    query = query.OrderBy(w => EF.Property<object>(w, paginationQueryDto.SortBy));
                }
            }

            //TODO; establecer selectionde campos
            // if (paginationQueryDto.SelectedProperties != null || paginationQueryDto.SelectedProperties.Count!=0 ) 
            // {
            // Console.WriteLine("campos");
            // ApplySelect(query, paginationQueryDto.SelectedProperties);
            // }
            // else
            // {
            // query = (IQueryable<Workflow>)query.Select(w => new
            // {
            // w.Name,
            // w.Description,
            // w.Code
            // });
            // }

            if (paginationQueryDto.RequirePage)
            {
                var totalItems = await query.CountAsync();

                var items = await query
                   .Skip((paginationQueryDto.Page - 1) * paginationQueryDto.PageSize)
                   .Take(paginationQueryDto.PageSize).Select(w => new WorkflowToListDto
                   {
                       Id = w.Id,
                       Name = w.Name,
                       Description = w.Description,
                       Code = w.Code
                   }).ToListAsync();

                return new PaginatedResponse<WorkflowToListDto>
                {
                    Items = items,
                    Pagination = new PaginationHeader
                    {
                        CurrentPage = paginationQueryDto.Page,
                        PageSize = paginationQueryDto.PageSize,
                        TotalItems = totalItems,
                        TotalPages = (int)Math.Ceiling(totalItems / (float)paginationQueryDto.PageSize)
                    }
                };
            }
            return await query.Select(w => new WorkflowToListDto
            {
                Id = w.Id,
                Name = w.Name,
                Description = w.Description,
                Code = w.Code
            }).ToListAsync();
        }

        public async Task<WorkflowToListDto> GetWorkflowDetailById(int id)
        {
            return await _context.Set<Workflow>()
       .Where(w => w.Id == id)
       .Select(w => new WorkflowToListDto
       {
           Id = w.Id,
           Name = w.Name,
           Description = w.Description,
           Code = w.Code,
           Nodes = w.Nodes.Select(n => new NodeToListDto
           {
               Id = n.Id,
               Name = n.Name,
               Description = n.Description,
               PositionX = n.PositionX,
               PositionY = n.PositionY,
           }).ToList(),
           Connections = _context.Set<Connection>()
               .Where(c => w.Nodes.Select(n => n.Id).Contains(c.FromNodeId))
               .Select(c => new ConnectionToListDto
               {
                   Switch = c.Switch,
                   FromNodeId = c.FromNodeId,
                   ToNodeId = c.ToNodeId
               })
               .Distinct()
               .ToList()
       })
       .FirstOrDefaultAsync();
        }
        public async Task<Workflow> GetWorkflowById(int Id)
        {
            return await _context.Workflows.FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task AddWorkflow(Workflow workflow)
        {
            await _context.Workflows.AddAsync(workflow);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateWorkflow(Workflow workflow)
        {
            _context.Workflows.Update(workflow);
            await _context.SaveChangesAsync();
        }
    }
}