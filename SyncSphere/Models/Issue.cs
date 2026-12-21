using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class Issue
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IssueId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [Required]
        [StringLength(4000)]
        public string Description { get; set; }

        public int ReportedBy { get; set; }

        public int? AssignedTo { get; set; }

        public IssuePriority Priority { get; set; }

        public IssueStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual User Reporter { get; set; }
        public virtual User AssignedToUser { get; set; }
        public virtual ICollection<IssueComment> Comments { get; set; } = new HashSet<IssueComment>();
    }
}
