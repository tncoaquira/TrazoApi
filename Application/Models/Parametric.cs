using System.Text.RegularExpressions;
using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Parametric : AuditParams
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public int GroupId { get; set; }

        public Group Group { get; set; }

    }
}