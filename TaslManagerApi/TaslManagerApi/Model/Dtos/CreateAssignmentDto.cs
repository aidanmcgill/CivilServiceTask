namespace TaskManagerApi.Model.Dtos
{
    public class CreateAssignmentDto
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public DateTime Deadline { get; set; }
        public int? Difficulty { get; set; }
        public int? Priority { get; set; }
    }
}
