using System.ComponentModel.DataAnnotations;

namespace TrazoApi.Common.Dtos
{
    public class PaginationQueryDto
    {
        [Required(ErrorMessage = "RequirePage es obligatorio.")]
        public bool RequirePage { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page debe ser mayor a 0.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "PageSize debe estar entre 1 y 100.")]
        public int PageSize { get; set; } = 10;

        public string Filter { get; set; }

        public string SortBy { get; set; }

        [RegularExpression("asc|desc", ErrorMessage = "SortDirection debe ser 'ASC' o 'DESC'.")]
        public string SortDirection { get; set; }

        public List<string> SelectedProperties { get; set; } = [];

    }
}