using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Container : AuditParams
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int OrganizationId { get; set; }
        public int? ParentContainerId { get; set; }
        
        public Container ParentContainer { get; set; }
        public ICollection<Container> ChildContainers { get; set; }
        public virtual ICollection<Node> Nodes { get; set; }
        public ICollection<ContainerField> ContainerFields { get; set; }
        public ICollection<DataSet> DataSets { get; set; }

    }
}