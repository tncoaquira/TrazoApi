using TrazoApi.Application.Dtos.Connection;
using TrazoApi.Application.Dtos.Node;

namespace TrazoApi.Application.Dtos.Workflow
{
    public class WorkflowToListDto
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public virtual ICollection<NodeToListDto> Nodes { get; set; }
        public virtual ICollection<ConnectionToListDto> Connections { get; set; }
    }
}