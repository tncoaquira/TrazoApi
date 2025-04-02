using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class ConnectionRepository(DataContext context) : IConnectionRepository
    {
        private readonly DataContext _context = context;
        public async Task<Connection> GetConnectionById(int Id)
        {
            return await _context.Connections.FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task AddConnection(Connection Connection)
        {
            await _context.Connections.AddAsync(Connection);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateConnection(Connection Connection)
        {
            _context.Connections.Update(Connection);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteConnection(Connection Connection)
        {
            _context.Connections.Remove(Connection);
            await _context.SaveChangesAsync();
        }
    }
}