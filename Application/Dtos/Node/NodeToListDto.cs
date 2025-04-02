namespace TrazoApi.Application.Dtos.Node
{
    public class NodeToListDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public float PositionX { get; set; }
        public float PositionY { get; set; }
        public int ContainerId { get; set; }
    }
}