using System.ComponentModel.DataAnnotations;
using TrazoApi.Application.Settings;
using TrazoApi.Common.Validators;

namespace TrazoApi.Application.Dtos.Field
{
    public class FieldToUpdateDto
    {
        [Required(ErrorMessage = "Id obligatorio.")]
        public int Id { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Label { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Name { get; set; }
        public string? Format { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Icon { get; set; }

        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        [ValidType(typeof(FieldTypes), ErrorMessage = "Tipo inválido.")]
        public string Type { get; set; }

        public string Initial { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string Description { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int OrganizationId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int ContainerId { get; set; }
    }


}
