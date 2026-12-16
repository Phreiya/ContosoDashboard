using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoDashboard.Models;

public class DocumentActivity
{
    [Key] public int DocumentActivityId { get; set; }
    public int? DocumentId { get; set; }
    [Required] public int ActorUserId { get; set; }
    [Required, MaxLength(30)] public string Action { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    [MaxLength(1000)] public string? Details { get; set; }
    [ForeignKey(nameof(DocumentId))] public virtual Document? Document { get; set; }
    [ForeignKey(nameof(ActorUserId))] public virtual User ActorUser { get; set; } = null!;
}
