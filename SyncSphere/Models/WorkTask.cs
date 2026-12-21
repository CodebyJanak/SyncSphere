using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class WorkTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TaskId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(4000)]
        public string Description { get; set; }

        public int CreatedBy { get; set; }

        public int? AssignedTo { get; set; }

        public TaskPriority Priority { get; set; }

        public TaskStatus Status { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual User CreatedByUser { get; set; }
        public virtual User AssignedToUser { get; set; }
        public virtual ICollection<TaskComment> Comments { get; set; } = new HashSet<TaskComment>();
        public virtual ICollection<TaskAttachment> Attachments { get; set; } = new HashSet<TaskAttachment>();
    }
}
