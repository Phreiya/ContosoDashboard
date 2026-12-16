using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoDashboard.Models;

public class DocumentShare : IValidatableObject
{
    [Key] public int DocumentShareId { get; set; }
    [Required] public int DocumentId { get; set; }
    public int? RecipientUserId { get; set; }
    [MaxLength(100)] public string? TeamKey { get; set; }
    [Required] public int SharedByUserId { get; set; }
    public DateTime SharedAtUtc { get; set; } = DateTime.UtcNow;
    [ForeignKey(nameof(DocumentId))] public virtual Document Document { get; set; } = null!;
    [ForeignKey(nameof(RecipientUserId))] public virtual User? RecipientUser { get; set; }
    [ForeignKey(nameof(SharedByUserId))] public virtual User SharedByUser { get; set; } = null!;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var hasRecipient = RecipientUserId.HasValue;
        var hasTeam = !string.IsNullOrWhiteSpace(TeamKey);
        if (hasRecipient == hasTeam)
            yield return new ValidationResult("Exactly one of RecipientUserId or TeamKey must be set.",
                new[] { nameof(RecipientUserId), nameof(TeamKey) });
    }
}
