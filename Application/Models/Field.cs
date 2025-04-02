using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Field : AuditParams
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string? Icon { get; set; }
        public string Type { get; set; }
        public string? Initial { get; set; }
        public string? Format { get; set; }
        public string? Description { get; set; }
        public int DropdownListId { get; set; }
        public int OrganizationId { get; set; }
        public ICollection<ContainerField> ContainerFields { get; set; }
        public ICollection<DataSet> DataSets { get; set; }
        
    }
}