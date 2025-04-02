using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Connection : AuditParams
    {
        public int? Switch { get; set; }
        public int FromNodeId {get; set;}
        public int ToNodeId {get; set;}
        public Node FromNode {get; set;}
        public Node ToNode {get; set;}
    }
}