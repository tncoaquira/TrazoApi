using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Dtos.Field;
using TrazoApi.Application.Dtos.Container;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class ContainerRepository(DataContext context) : IContainerRepository
    {
        private readonly DataContext _context = context;

        public async Task<object> GetContainersByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {

            IQueryable<Container> query = _context.Set<Container>().Where(x => x.OrganizationId == organizationId && x.DeletedAt == null);

            if (paginationQueryDto.Filter != null)
            {
                query = query.Where(w =>
                     w.Name.Contains(paginationQueryDto.Filter) ||
                     w.Description.Contains(paginationQueryDto.Filter));
            }

            if (paginationQueryDto.SortBy != null)
            {
                if (paginationQueryDto.SortDirection != null
                        && paginationQueryDto.SortDirection.Equals("DESC", StringComparison.OrdinalIgnoreCase))
                {
                    //TODO: validar que el campo exista antes de consultar
                    query = query.OrderByDescending(w => EF.Property<object>(w, paginationQueryDto.SortBy));
                }
                else
                {
                    query = query.OrderBy(w => EF.Property<object>(w, paginationQueryDto.SortBy));
                }
            }

            if (paginationQueryDto.RequirePage)
            {
                var totalItems = await query.CountAsync();

                var items = await query
                   .Skip((paginationQueryDto.Page - 1) * paginationQueryDto.PageSize)
                   .Take(paginationQueryDto.PageSize).Select(w => new ContainerToListDto
                   {
                       Id = w.Id,
                       Name = w.Name,
                       Description = w.Description,
                       Type= w.Type,
                       Code = w.Code,
                       ParentContainerId=w.ParentContainerId
                   }).ToListAsync();

                return new PaginatedResponse<ContainerToListDto>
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
            return await query.Select(w => new ContainerToListDto
            {
                Id = w.Id,
                Name = w.Name,
                Description = w.Description,
                Type= w.Type,
                Code = w.Code,
                ParentContainerId=w.ParentContainerId
            }).ToListAsync();
        }

        public async Task<object> GetContainerFieldsById(int Id)
        {
            return await _context.Containers
                .Where(f => f.Id == Id)
                .Select(f => new ContainerToListDto
                {
                    Id = f.Id,
                    Code = f.Code,
                    Name = f.Name,
                    Type= f.Type,
                    Description = f.Description,
                    Fields = f.ContainerFields.Select(ff => new FieldToListDto
                    {
                        Id = ff.Field.Id,
                        Label = ff.Field.Label,
                        Name = ff.Field.Name,
                        Icon = ff.Field.Icon,
                        Type = ff.Field.Type,
                        Initial = ff.Field.Initial,
                        Description = ff.Field.Description
                    }).ToList()
                }).FirstOrDefaultAsync();
        }
        public async Task<Container> GetContainerById(int Id)
        {
            return await _context.Containers.FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task AddContainer(Container Container)
        {
            await _context.Containers.AddAsync(Container);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateContainer(Container Container)
        {
            _context.Containers.Update(Container);
            await _context.SaveChangesAsync();
        }
    }
}