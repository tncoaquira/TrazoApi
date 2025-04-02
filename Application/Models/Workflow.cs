using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Workflow : AuditParams
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int OrganizationId { get; set; }
        public virtual ICollection<Node> Nodes { get; set; }
        
    }
}