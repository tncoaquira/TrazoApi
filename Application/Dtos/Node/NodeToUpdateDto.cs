using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Application.Dtos.Node
{
    public class NodeToUpdateDto
    {
        [Required(ErrorMessage = "Id obligatorio.")]
        public int Id { get; set; }
        [StringLength(100, ErrorMessage = "Máx. 100 caracteres.")]
        public string Name { get; set; }

        [StringLength(300, ErrorMessage = "Máx. 300 caracteres.")]
        public string Description { get; set; }

        [Range(-10000, 10000, ErrorMessage = "Valor inválido.")]
        public float PositionX { get; set; }

        [Range(-10000, 10000, ErrorMessage = "Valor inválido.")]
        public float PositionY { get; set; }
        
        [Range(1, int.MaxValue, ErrorMessage = "Número positivo.")]
        public int? ContainerId { get; set; }
    }
}
