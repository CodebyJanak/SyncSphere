using System.Data.Entity;
using SyncSphere.Models;

namespace SyncSphere.Data
{
    public class ApplicationDbContext : DbContext
    {
        static ApplicationDbContext()
        {
            Database.SetInitializer<ApplicationDbContext>(null);
        }

        public ApplicationDbContext()
            : base("name=SyncSphereDB")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<WorkTask> WorkTasks { get; set; }
        public DbSet<TaskComment> TaskComments { get; set; }
        public DbSet<TaskAttachment> TaskAttachments { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<ConversationMember> ConversationMembers { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Issue> Issues { get; set; }
        public DbSet<IssueComment> IssueComments { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }
        public DbSet<RevokedAccessToken> RevokedAccessTokens { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(user => user.Email)
                .IsUnique()
                .HasName("IX_Users_Email");

            modelBuilder.Entity<Role>()
                .HasIndex(role => role.RoleName)
                .IsUnique()
                .HasName("IX_Roles_RoleName");

            modelBuilder.Entity<TeamMember>()
                .HasIndex(member => new { member.TeamId, member.UserId })
                .IsUnique()
                .HasName("IX_TeamMembers_TeamId_UserId");

            modelBuilder.Entity<ConversationMember>()
                .HasIndex(member => new { member.ConversationId, member.UserId })
                .IsUnique()
                .HasName("IX_ConversationMembers_ConversationId_UserId");

            modelBuilder.Entity<WorkTask>()
                .HasRequired(task => task.CreatedByUser)
                .WithMany(user => user.CreatedTasks)
                .HasForeignKey(task => task.CreatedBy)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<WorkTask>()
                .HasOptional(task => task.AssignedToUser)
                .WithMany(user => user.AssignedTasks)
                .HasForeignKey(task => task.AssignedTo)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Issue>()
                .HasRequired(issue => issue.Reporter)
                .WithMany(user => user.ReportedIssues)
                .HasForeignKey(issue => issue.ReportedBy)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Issue>()
                .HasOptional(issue => issue.AssignedToUser)
                .WithMany(user => user.AssignedIssues)
                .HasForeignKey(issue => issue.AssignedTo)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<User>()
                .HasRequired(user => user.Role)
                .WithMany(role => role.Users)
                .HasForeignKey(user => user.RoleId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TeamMember>()
                .HasRequired(member => member.Team)
                .WithMany(team => team.Members)
                .HasForeignKey(member => member.TeamId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TeamMember>()
                .HasRequired(member => member.User)
                .WithMany(user => user.TeamMemberships)
                .HasForeignKey(member => member.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskComment>()
                .HasRequired(comment => comment.Task)
                .WithMany(task => task.Comments)
                .HasForeignKey(comment => comment.TaskId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskComment>()
                .HasRequired(comment => comment.User)
                .WithMany(user => user.TaskComments)
                .HasForeignKey(comment => comment.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskAttachment>()
                .HasRequired(attachment => attachment.Task)
                .WithMany(task => task.Attachments)
                .HasForeignKey(attachment => attachment.TaskId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<TaskAttachment>()
                .HasRequired(attachment => attachment.UploadedByUser)
                .WithMany(user => user.UploadedTaskAttachments)
                .HasForeignKey(attachment => attachment.UploadedBy)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ConversationMember>()
                .HasRequired(member => member.Conversation)
                .WithMany(conversation => conversation.Members)
                .HasForeignKey(member => member.ConversationId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ConversationMember>()
                .HasRequired(member => member.User)
                .WithMany(user => user.ConversationMemberships)
                .HasForeignKey(member => member.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Message>()
                .HasRequired(message => message.Conversation)
                .WithMany(conversation => conversation.Messages)
                .HasForeignKey(message => message.ConversationId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Message>()
                .HasRequired(message => message.Sender)
                .WithMany(user => user.SentMessages)
                .HasForeignKey(message => message.SenderId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Notification>()
                .HasRequired(notification => notification.User)
                .WithMany(user => user.Notifications)
                .HasForeignKey(notification => notification.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<IssueComment>()
                .HasRequired(comment => comment.Issue)
                .WithMany(issue => issue.Comments)
                .HasForeignKey(comment => comment.IssueId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<IssueComment>()
                .HasRequired(comment => comment.User)
                .WithMany(user => user.IssueComments)
                .HasForeignKey(comment => comment.UserId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ActivityLog>()
                .HasRequired(activity => activity.User)
                .WithMany(user => user.ActivityLogs)
                .HasForeignKey(activity => activity.UserId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}
