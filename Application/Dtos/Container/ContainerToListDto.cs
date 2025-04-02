using TrazoApi.Application.Dtos.Field;

namespace TrazoApi.Application.Dtos.Container
{
    public class ContainerToListDto
    {         
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public int? ParentContainerId { get; set; }
        public ICollection<FieldToListDto> Fields { get; set; }
    }
}