namespace TrazoApi.Application.Dtos.Connection
{
    public class ConnectionToListDto
    {
        public int? Switch { get; set; }
        public int FromNodeId { get; set; }
        public int ToNodeId { get; set; }
    }
}