namespace CrudWebApi.Dtos;

public record CreateTaskDto {
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required DateTime DueDate { get; set; }
    public required string Priority { get; set; }
}