using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class DataSet : AuditParams
    {
        public string Value { get; set; }
        public string Type { get; set; }
        public int Row { get; set; }
        public string Format { get; set; }
        public int AuxValue { get; set; }
        public int FieldId { get; set; }
        public int ContainerId { get; set; }
        public int ProcedureId { get; set; }

        public Field Field { get; set; }
        public Container Container { get; set; }
        public Procedure Procedure { get; set; }
    }
}