using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class ContainerField : AuditParams
    {
        public int IsRequire { get; set; }
        public int OrderPresentation { get; set; }
        public int FieldId { get; set; }
        public int ContainerId { get; set; }

        public Field Field { get; set; }
        public Container Container { get; set; }
    }
}