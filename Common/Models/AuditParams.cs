namespace TrazoApi.Common.Models
{
    public class AuditParams
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public int? CreatedById { get; set; }
        public int? UpdatedById { get; set; }
        public int? DeletedById { get; set; }

        public AuditParams()
        {
            CreatedAt = DateTime.Now;
        }
    }
}