using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class DropdownOption : AuditParams
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DropdownListId { get; set; }
        public int OrganizationId { get; set; }
        public DropdownList DropdownList { get; set; }

    }
}