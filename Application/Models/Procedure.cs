using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Procedure : AuditParams
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Carpeta { get; set; }
        public int CategoryCod { get; set; }
        public string Status { get; set; } = string.Empty;
        public int WorkflowId { get; set; }
        public int CompanyId { get; set; }
        public int OrganizationId { get; set; }

        public Company Company { get; set; }
        public ICollection<DataSet> DataSets { get; set; }
    }
    
}