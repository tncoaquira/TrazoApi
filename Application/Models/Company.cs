using TrazoApi.Common.Models;

namespace TrazoApi.Application.Models
{
    public class Company : AuditParams
    {
        public string Code { get; set; }
        public string Type { get; set; }
        public string RazonSocial { get; set; }
        public string Nit { get; set; }
        public string LogoUrl { get; set; }
        public string Gps { get; set; }
        public DateOnly Openingdate { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Contact { get; set; }
        public string PhotoUrl { get; set; }
        public string FundaEmpresa { get; set; }
        public int CategoryCod { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string Details { get; set; }
        public string CommercialActivity { get; set; }

        public virtual ICollection<Procedure> Procedures {get; set;}
    }
}