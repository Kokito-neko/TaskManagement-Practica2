using CrudWebApi.Models;
using CrudWebApi.Dtos;

var builder = WebApplication.CreateBuilder(args);


var app = builder.Build();


app.UseHttpsRedirection();

// Agrupamos las rutas bajo /api/v1 como lo hace tu profesor
var api = app.MapGroup("/api/v1");

// === Datos de Prueba en Memoria ===
List<TodoTask> tasks = [
  new() {
    Id = 1,
    Title = "Preparar presentación de Base de Datos",
    Description = "Organizar las diapositivas y poner ejemplos",
    DueDate = DateTime.Parse("2026-06-09"),
    Status = "Completado",
    Priority = "Baja"
  }
];

var nextId = 2; // El siguiente ID automático

// Listas de validación
var validStatuses = new[] { "Pendiente", "En Progreso", "Completado" };
var validPriorities = new[] { "Baja", "Media", "Alta" };

// === Métodos del CRUD === 

// 1. OBTENER TODAS LAS TAREAS (GET /api/v1/tareas)
api.MapGet("/tareas", () => Results.Ok(tasks));

// 2. OBTENER TAREA POR ID (GET /api/v1/tarea/{id})
api.MapGet("/tarea/{id:int}", (int id) => {
  var task = tasks.FirstOrDefault(t => t.Id == id);
  return task is null 
    ? Results.NotFound(new { Message = $"Tarea con ID {id} no encontrada." }) 
    : Results.Ok(task);
});

// 3. CREAR UNA TAREA (POST /api/v1/tarea)
api.MapPost("/tarea", (CreateTaskDto taskDto) => {
  if (string.IsNullOrWhiteSpace(taskDto.Title)) {
    return Results.BadRequest(new { Message = "El título es obligatorio." });
  }

  var newTask = new TodoTask {
    Id = nextId++,
    Title = taskDto.Title,
    Description = taskDto.Description,
    DueDate = taskDto.DueDate,
    Status = "Pendiente",
    Priority = taskDto.Priority
  };

  tasks.Add(newTask);
  return Results.Created($"/api/v1/tarea/{newTask.Id}", newTask);
});

// 4. ACTUALIZACIÓN COMPLETA (PUT /api/v1/tarea/{id})
api.MapPut("/tarea/{id:int}", (int id, UpdateTaskDto taskDto) => {
  var task = tasks.FirstOrDefault(t => t.Id == id);
  if (task is null) return Results.NotFound(new { Message = "Tarea no encontrada." });

  if (string.IsNullOrWhiteSpace(taskDto.Title)) return Results.BadRequest(new { Message = "El título es requerido." });

  task.Title = taskDto.Title;
  task.Description = taskDto.Description;
  task.DueDate = taskDto.DueDate;
  task.Status = taskDto.Status;
  task.Priority = taskDto.Priority;

  return Results.Ok(task);
});

// 5. ACTUALIZACIÓN PARCIAL (PATCH /api/v1/tarea/{id})
api.MapPatch("/tarea/{id:int}", (int id, PatchTaskDto taskDto) => {
  var task = tasks.FirstOrDefault(t => t.Id == id);
  if (task is null) return Results.NotFound(new { Message = "Tarea no encontrada." });

  if (taskDto.Title is not null) task.Title = taskDto.Title;
  if (taskDto.Description is not null) task.Description = taskDto.Description;
  if (taskDto.DueDate is not null) task.DueDate = taskDto.DueDate.Value;

  if (taskDto.Status is not null) {
    if (!validStatuses.Contains(taskDto.Status, StringComparer.OrdinalIgnoreCase)) return Results.BadRequest(new { Message = "Estado inválido." });
    task.Status = taskDto.Status;
  }

  if (taskDto.Priority is not null) {
    if (!validPriorities.Contains(taskDto.Priority, StringComparer.OrdinalIgnoreCase)) return Results.BadRequest(new { Message = "Prioridad inválida." });
    task.Priority = taskDto.Priority;
  }

  return Results.Ok(task);
});

// 6. ELIMINAR TAREA (DELETE /api/v1/tarea/{id})
api.MapDelete("/tarea/{id:int}", (int id) => {
  var task = tasks.FirstOrDefault(t => t.Id == id);
  if (task is null) return Results.NotFound(new { Message = "Tarea no encontrada." });

  tasks.Remove(task);
  return Results.Ok(new { Message = "Tarea eliminada exitosamente." });
});

app.Run();