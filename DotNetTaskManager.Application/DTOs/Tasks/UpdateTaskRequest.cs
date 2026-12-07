
using System.ComponentModel.DataAnnotations;

namespace DotNetTaskManager.Application.DTOs.Tasks;

public class UpdateTaskRequest
{
    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(150, ErrorMessage = "Task title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    public string? Description { get; set; }

    public Guid? AssignedToId { get; set; }

    [RegularExpression("^(Low|Medium|High)$",
        ErrorMessage = "Priority must be Low, Medium or High.")]
    public string Priority { get; set; } = "Medium";

    [RegularExpression("^(Todo|InProgress|Done)$",
        ErrorMessage = "Status must be Todo, InProgress or Done.")]
    public string Status { get; set; } = "Todo";

    public DateTime? DueDate { get; set; }
}
