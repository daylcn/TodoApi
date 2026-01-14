using TodoApi.Domain.Exceptions;

namespace TodoApi.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public int Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    protected TaskItem() { }

    public TaskItem(string userId, string title, string? description, int priority, DateTime? dueDate)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        SetTitle(title);
        SetPriority(priority);
        Description = description;
        DueDate = dueDate;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string? description, int priority, DateTime? dueDate)
    {
        if (IsCompleted)
            throw new DomainException("Não é permitido atualizar tarefa concluída.");

        SetTitle(title);
        SetPriority(priority);
        Description = description;
        DueDate = dueDate;
    }

    public void Complete()
    {
        if (IsCompleted)
            throw new DomainException("Tarefa já concluída.");

        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length < 3 || title.Length > 80)
            throw new DomainException("Título inválido.");

        Title = title;
    }

    private void SetPriority(int priority)
    {
        if (priority < 1 || priority > 3)
            throw new DomainException("Prioridade inválida.");

        Priority = priority;
    }
}
