using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class ContainerFieldRepository(DataContext context) : IContainerFieldRepository
    {
        private readonly DataContext _context = context;
        public async Task AddContainerField(ContainerField ContainerField)
        {
            await _context.ContainerFields.AddAsync(ContainerField);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateContainerField(ContainerField ContainerField)
        {
            _context.ContainerFields.Update(ContainerField);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteContainerField(ContainerField ContainerField)
        {
            _context.ContainerFields.Remove(ContainerField);
            await _context.SaveChangesAsync();
        }
    }
}