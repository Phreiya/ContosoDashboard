using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContosoDashboard.Models;

public class Document
{
    [Key]
    public int DocumentId { get; set; }
    [Required, MaxLength(255)]
    public string Title { get; set; } = string.Empty;
    [MaxLength(2000)]
    public string? Description { get; set; }
    [Required, MaxLength(100)]
    public string Category { get; set; } = string.Empty;
    [Required]
    public int UploaderUserId { get; set; }
    public int? ProjectId { get; set; }
    public int? TaskId { get; set; }
    [Required, MaxLength(1024)]
    public string StoragePath { get; set; } = string.Empty;
    [Required, MaxLength(255)]
    public string OriginalFileName { get; set; } = string.Empty;
    [Range(1, 26214400)]
    public long FileSizeBytes { get; set; }
    [Required, MaxLength(255)]
    public string FileType { get; set; } = string.Empty;
    public DateTime UploadDateUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedDateUtc { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UploaderUserId))]
    public virtual User Uploader { get; set; } = null!;
    [ForeignKey(nameof(ProjectId))]
    public virtual Project? Project { get; set; }
    [ForeignKey(nameof(TaskId))]
    public virtual TaskItem? Task { get; set; }
    public virtual ICollection<DocumentTag> Tags { get; set; } = new List<DocumentTag>();
    public virtual ICollection<DocumentShare> Shares { get; set; } = new List<DocumentShare>();
    public virtual ICollection<DocumentActivity> Activities { get; set; } = new List<DocumentActivity>();
}
