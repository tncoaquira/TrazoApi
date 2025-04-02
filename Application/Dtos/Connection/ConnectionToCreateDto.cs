using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Application.Dtos.Connection
{
    public class ConnectionToCreateDto
    {
        [Range(0, 1, ErrorMessage = "Valor inválido para Switch.")]
        public int Switch { get; set; }

        [Required(ErrorMessage = "FromNodeId requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Número positivo para FromNodeId.")]
        public int FromNodeId { get; set; }

        [Required(ErrorMessage = "ToNodeId requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Número positivo para ToNodeId.")]
        public int ToNodeId { get; set; }
    }
}
