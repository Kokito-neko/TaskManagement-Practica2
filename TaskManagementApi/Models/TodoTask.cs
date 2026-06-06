namespace CrudWebApi.Models;

public class TodoTask
{
    public int Id { get; set; }
    public required string Title { get; set; }        // Título de la tarea
    public required string Description { get; set; }  // Descripción
    public required DateTime DueDate { get; set; }     // Fecha de vencimiento
    public string Status { get; set; } = "Pendiente"; // Estado por defecto
    public string Priority { get; set; } = "Media";    // Prioridad por defecto
}