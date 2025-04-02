using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Application.Dtos.Workflow
{
    public class WorkflowToUpdateDto
    {
        [Required(ErrorMessage = "Id obligatorio.")]
        public int Id { get; set; }
        
        [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Code { get; set; }

        [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string Description { get; set; }
   
    }
}
