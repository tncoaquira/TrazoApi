using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Application.Dtos.Workflow
{
    public class WorkflowToCreateDto
    {
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Code { get; set; }

        [Required(ErrorMessage = "Name obligatorio.")]
        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "OrganizationId obligatorio.")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe ser positivo.")]
        public int OrganizationId { get; set; }
    }
}
