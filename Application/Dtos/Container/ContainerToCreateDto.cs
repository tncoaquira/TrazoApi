using System.ComponentModel.DataAnnotations;
using TrazoApi.Application.Settings;
using TrazoApi.Common.Validators;

namespace TrazoApi.Application.Dtos.Container
{
    public class ContainerToCreateDto
    {
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Name obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Type obligatorio.")]
        [ValidType(typeof(ContainerTypes), ErrorMessage = "Tipo inválido.")]
        public string Type { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "OrganizationId obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int OrganizationId { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int? NodeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int? ParentContainerId { get; set; }
    }
}