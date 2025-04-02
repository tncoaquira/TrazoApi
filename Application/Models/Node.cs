using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Node : AuditParams
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public int? ContainerId { get; set; }
        public int WorkflowId { get; set; }
        public Workflow Workflow { get; set; }
        public Container Container { get; set; }
        public virtual ICollection<Connection> Connections { get; set; }
    }
}