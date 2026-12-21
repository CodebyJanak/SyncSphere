using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(256)]
        public string Email { get; set; }

        [Required]
        [StringLength(512)]
        public string PasswordHash { get; set; }

        public int RoleId { get; set; }

        [StringLength(500)]
        public string ProfileImage { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public virtual Role Role { get; set; }
        public virtual ICollection<TeamMember> TeamMemberships { get; set; } = new HashSet<TeamMember>();
        public virtual ICollection<WorkTask> CreatedTasks { get; set; } = new HashSet<WorkTask>();
        public virtual ICollection<WorkTask> AssignedTasks { get; set; } = new HashSet<WorkTask>();
        public virtual ICollection<TaskComment> TaskComments { get; set; } = new HashSet<TaskComment>();
        public virtual ICollection<TaskAttachment> UploadedTaskAttachments { get; set; } = new HashSet<TaskAttachment>();
        public virtual ICollection<ConversationMember> ConversationMemberships { get; set; } = new HashSet<ConversationMember>();
        public virtual ICollection<Message> SentMessages { get; set; } = new HashSet<Message>();
        public virtual ICollection<Notification> Notifications { get; set; } = new HashSet<Notification>();
        public virtual ICollection<Issue> ReportedIssues { get; set; } = new HashSet<Issue>();
        public virtual ICollection<Issue> AssignedIssues { get; set; } = new HashSet<Issue>();
        public virtual ICollection<IssueComment> IssueComments { get; set; } = new HashSet<IssueComment>();
        public virtual ICollection<ActivityLog> ActivityLogs { get; set; } = new HashSet<ActivityLog>();
    }
}
