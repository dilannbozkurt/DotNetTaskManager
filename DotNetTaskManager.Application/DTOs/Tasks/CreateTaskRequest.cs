
using System.ComponentModel.DataAnnotations;

namespace DotNetTaskManager.Application.DTOs.Tasks;

public class CreateTaskRequest
{
    [Required(ErrorMessage = "Task title is required.")]
    [MaxLength(150, ErrorMessage = "Task title cannot exceed 150 characters.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
    public string? Description { get; set; }

    [Required]
    public Guid ProjectId { get; set; }

    public Guid? AssignedToId { get; set; }

    [RegularExpression("^(Low|Medium|High)$",
        ErrorMessage = "Priority must be Low, Medium or High.")]
    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }
}
