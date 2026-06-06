namespace CrudWebApi.Dtos;

public record UpdateTaskDto {
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required DateTime DueDate { get; set; }
    public required string Status { get; set; }
    public required string Priority { get; set; }
}