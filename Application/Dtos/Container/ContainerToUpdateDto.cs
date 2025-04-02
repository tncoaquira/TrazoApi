using System.ComponentModel.DataAnnotations;
using TrazoApi.Application.Settings;
using TrazoApi.Common.Validators;

namespace TrazoApi.Application.Dtos.Container
{
    public class ContainerToUpdateDto
    {
        [Required(ErrorMessage = "Id obligatorio.")]
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Code { get; set; }

        [ValidType(typeof(ContainerTypes), ErrorMessage = "Tipo inválido.")]
        public string Type { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string Description { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int? ParentContainerId { get; set; }
    }
}
