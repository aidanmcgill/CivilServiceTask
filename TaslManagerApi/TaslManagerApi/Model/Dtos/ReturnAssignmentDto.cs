namespace TaskManagerApi.Model.Dtos
{
    public class ReturnAssignmentDto
    {
        public Guid Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime Created { get; set; }
        public DateTime Deadline { get; set; }
        public int Status { get; set; }
        public int? Difficulty { get; set; }
        public int? Priority { get; set; }
    }
}
