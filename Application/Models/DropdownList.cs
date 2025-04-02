using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class DropdownList : AuditParams
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string UrlLabel { get; set; }
        public int OrganizationId { get; set; }
        public ICollection<DropdownOption> DropdownOptions { get; set; }

    }
}