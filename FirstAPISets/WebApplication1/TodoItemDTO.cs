namespace WebApplication1;

public class TodoItemDTO
{
    public int ID { get; set; }
    public string? Name { get; set; }
    public bool IsComplete { get; set; }
    public TodoItemDTO() { }
    public TodoItemDTO(Todo todoItem) =>
        (ID, Name, IsComplete) = (todoItem.Id, todoItem.Name, todoItem.IsComplete);
}