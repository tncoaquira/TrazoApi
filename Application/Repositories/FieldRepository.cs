using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Dtos.Field;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Common.Dtos;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class FieldRepository(DataContext context) : IFieldRepository
    {
        private readonly DataContext _context = context;

        public async Task<object> GetFieldsByOrganizationId(PaginationQueryDto paginationQueryDto, int organizationId)
        {

            IQueryable<Field> query = _context.Set<Field>().Where(x => x.OrganizationId == organizationId && x.DeletedAt == null);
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

            if (paginationQueryDto.RequirePage)
            {
                var totalItems = await query.CountAsync();

                var items = await query
                   .Skip((paginationQueryDto.Page - 1) * paginationQueryDto.PageSize)
                   .Take(paginationQueryDto.PageSize).Select(w => new FieldToListDto
                   {
                       Label = w.Label,
                       Name = w.Name,
                       Icon = w.Icon,
                       Type = w.Type,
                       Initial = w.Initial,
                       Format = w.Format,
                       Description = w.Description,
                   }).ToListAsync();

                return new PaginatedResponse<FieldToListDto>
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
            return await query.Select(w => new FieldToListDto
            {
                Label = w.Label,
                Name = w.Name,
                Icon = w.Icon,
                Type = w.Type,
                Initial = w.Initial,
                Format = w.Format,
                Description = w.Description,
            }).ToListAsync();
        }

        public async Task<Field> GetFieldById(int Id)
        {
            return await _context.Fields.FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task AddField(Field Field)
        {
            await _context.Fields.AddAsync(Field);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateField(Field Field)
        {
            _context.Fields.Update(Field);
            await _context.SaveChangesAsync();
        }
    }
}