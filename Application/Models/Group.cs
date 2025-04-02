using System.Text.RegularExpressions;
using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Group : AuditParams
    {
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Parametric> Parametrics { get; set; }

    }
}