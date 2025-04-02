namespace TrazoApi.Application.Dtos.Field
{
    public class FieldToListDto
    {
        public int Id {get; set;}
        public string Label { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Type { get; set; }
        public string Format { get; set; }
        public string Initial { get; set; }
        public string Description { get; set; }
    }
}