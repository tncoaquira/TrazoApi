namespace TrazoApi.Application.Dtos.Connection
{
    public class ConnectionToUpdateDto
    {
        public int Id { get; set; }
        public int? Switch { get; set; }
        public int FromNodeId { get; set; }
        public int ToNodeId { get; set; }
    }
}
