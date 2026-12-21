using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class IssueComment
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IssueCommentId { get; set; }

        public int IssueId { get; set; }

        public int UserId { get; set; }

        [Required]
        [StringLength(4000)]
        public string CommentText { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual Issue Issue { get; set; }
        public virtual User User { get; set; }
    }
}
