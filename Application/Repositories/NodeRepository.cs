using Microsoft.EntityFrameworkCore;
using TrazoApi.Application.Dtos.Connection;
using TrazoApi.Application.Dtos.Node;
using TrazoApi.Application.Models;
using TrazoApi.Application.Repositories.Interfaces;
using TrazoApi.Data;

namespace TrazoApi.Application.Repositories
{
    public class NodeRepository(DataContext context) : INodeRepository
    {
        private readonly DataContext _context = context;

        public async Task<Node> GetNodeById(int Id)
        {
            return await _context.Nodes.FirstOrDefaultAsync(m => m.Id == Id);
        }

        public async Task AddNode(Node Node)
        {
            await _context.Nodes.AddAsync(Node);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateNode(Node Node)
        {
            _context.Nodes.Update(Node);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteNode(Node Node)
        {
            _context.Nodes.Remove(Node);
            await _context.SaveChangesAsync();
        }
    }
}