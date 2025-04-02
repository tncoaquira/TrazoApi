using System.ComponentModel.DataAnnotations;
using TrazoApi.Application.Settings;
using TrazoApi.Common.Validators;

namespace TrazoApi.Application.Dtos.Node
{
    public class NodeToCreateDto
    { 
        [StringLength(100, ErrorMessage = "Máx. 100 caracteres.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Type obligatorio.")]
        [ValidType(typeof(NodeTypes), ErrorMessage = "Tipo inválido.")]
        public string Type { get; set; }

        [StringLength(300, ErrorMessage = "Máx. 300 caracteres.")]
        public string Description { get; set; }

        [Range(-10000, 10000, ErrorMessage = "Valor inválido.")]
        public float PositionX { get; set; }

        [Range(-10000, 10000, ErrorMessage = "Valor inválido.")]
        public float PositionY { get; set; }

        [Required(ErrorMessage = "WorkflowId requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Número positivo.")]
        public int WorkflowId { get; set; }
    }
}
