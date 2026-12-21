namespace SyncSphere.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOperationalEntityModels : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ActivityLogs",
                c => new
                    {
                        ActivityLogId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Action = c.String(nullable: false, maxLength: 100),
                        EntityName = c.String(nullable: false, maxLength: 100),
                        EntityId = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ActivityLogId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserId = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 150),
                        Email = c.String(nullable: false, maxLength: 256),
                        PasswordHash = c.String(nullable: false, maxLength: 512),
                        RoleId = c.Int(nullable: false),
                        ProfileImage = c.String(maxLength: 500),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.UserId)
                .ForeignKey("dbo.Roles", t => t.RoleId)
                .Index(t => t.Email, unique: true, name: "IX_Users_Email")
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.Issues",
                c => new
                    {
                        IssueId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 200),
                        Description = c.String(nullable: false, maxLength: 4000),
                        ReportedBy = c.Int(nullable: false),
                        AssignedTo = c.Int(),
                        Priority = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.IssueId)
                .ForeignKey("dbo.Users", t => t.AssignedTo)
                .ForeignKey("dbo.Users", t => t.ReportedBy)
                .Index(t => t.ReportedBy)
                .Index(t => t.AssignedTo);
            
            CreateTable(
                "dbo.IssueComments",
                c => new
                    {
                        IssueCommentId = c.Int(nullable: false, identity: true),
                        IssueId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        CommentText = c.String(nullable: false, maxLength: 4000),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.IssueCommentId)
                .ForeignKey("dbo.Issues", t => t.IssueId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.IssueId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.WorkTasks",
                c => new
                    {
                        TaskId = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 200),
                        Description = c.String(maxLength: 4000),
                        CreatedBy = c.Int(nullable: false),
                        AssignedTo = c.Int(),
                        Priority = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        StartDate = c.DateTime(),
                        DueDate = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.TaskId)
                .ForeignKey("dbo.Users", t => t.AssignedTo)
                .ForeignKey("dbo.Users", t => t.CreatedBy)
                .Index(t => t.CreatedBy)
                .Index(t => t.AssignedTo);
            
            CreateTable(
                "dbo.TaskAttachments",
                c => new
                    {
                        AttachmentId = c.Int(nullable: false, identity: true),
                        TaskId = c.Int(nullable: false),
                        FileName = c.String(nullable: false, maxLength: 255),
                        FilePath = c.String(nullable: false, maxLength: 1000),
                        UploadedBy = c.Int(nullable: false),
                        UploadedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.AttachmentId)
                .ForeignKey("dbo.WorkTasks", t => t.TaskId)
                .ForeignKey("dbo.Users", t => t.UploadedBy)
                .Index(t => t.TaskId)
                .Index(t => t.UploadedBy);
            
            CreateTable(
                "dbo.TaskComments",
                c => new
                    {
                        CommentId = c.Int(nullable: false, identity: true),
                        TaskId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        CommentText = c.String(nullable: false, maxLength: 4000),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CommentId)
                .ForeignKey("dbo.WorkTasks", t => t.TaskId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.TaskId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.ConversationMembers",
                c => new
                    {
                        ConversationMemberId = c.Int(nullable: false, identity: true),
                        ConversationId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        JoinedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ConversationMemberId)
                .ForeignKey("dbo.Conversations", t => t.ConversationId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => new { t.ConversationId, t.UserId }, unique: true, name: "IX_ConversationMembers_ConversationId_UserId");
            
            CreateTable(
                "dbo.Conversations",
                c => new
                    {
                        ConversationId = c.Int(nullable: false, identity: true),
                        ConversationName = c.String(maxLength: 200),
                        ConversationType = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ConversationId);
            
            CreateTable(
                "dbo.Messages",
                c => new
                    {
                        MessageId = c.Int(nullable: false, identity: true),
                        ConversationId = c.Int(nullable: false),
                        SenderId = c.Int(nullable: false),
                        MessageText = c.String(nullable: false, maxLength: 4000),
                        SentAt = c.DateTime(nullable: false),
                        IsEdited = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.MessageId)
                .ForeignKey("dbo.Conversations", t => t.ConversationId)
                .ForeignKey("dbo.Users", t => t.SenderId)
                .Index(t => t.ConversationId)
                .Index(t => t.SenderId);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        NotificationId = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 200),
                        Message = c.String(nullable: false, maxLength: 2000),
                        NotificationType = c.String(nullable: false, maxLength: 50),
                        IsRead = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.NotificationId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Roles",
                c => new
                    {
                        RoleId = c.Int(nullable: false, identity: true),
                        RoleName = c.String(nullable: false, maxLength: 50),
                        Description = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.RoleId)
                .Index(t => t.RoleName, unique: true, name: "IX_Roles_RoleName");
            
            CreateTable(
                "dbo.TeamMembers",
                c => new
                    {
                        TeamMemberId = c.Int(nullable: false, identity: true),
                        TeamId = c.Int(nullable: false),
                        UserId = c.Int(nullable: false),
                        JoinedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.TeamMemberId)
                .ForeignKey("dbo.Teams", t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => new { t.TeamId, t.UserId }, unique: true, name: "IX_TeamMembers_TeamId_UserId");
            
            CreateTable(
                "dbo.Teams",
                c => new
                    {
                        TeamId = c.Int(nullable: false, identity: true),
                        TeamName = c.String(nullable: false, maxLength: 150),
                        Description = c.String(maxLength: 1000),
                        CreatedAt = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.TeamId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ActivityLogs", "UserId", "dbo.Users");
            DropForeignKey("dbo.TeamMembers", "UserId", "dbo.Users");
            DropForeignKey("dbo.TeamMembers", "TeamId", "dbo.Teams");
            DropForeignKey("dbo.Users", "RoleId", "dbo.Roles");
            DropForeignKey("dbo.Notifications", "UserId", "dbo.Users");
            DropForeignKey("dbo.ConversationMembers", "UserId", "dbo.Users");
            DropForeignKey("dbo.ConversationMembers", "ConversationId", "dbo.Conversations");
            DropForeignKey("dbo.Messages", "SenderId", "dbo.Users");
            DropForeignKey("dbo.Messages", "ConversationId", "dbo.Conversations");
            DropForeignKey("dbo.WorkTasks", "CreatedBy", "dbo.Users");
            DropForeignKey("dbo.TaskComments", "UserId", "dbo.Users");
            DropForeignKey("dbo.TaskComments", "TaskId", "dbo.WorkTasks");
            DropForeignKey("dbo.TaskAttachments", "UploadedBy", "dbo.Users");
            DropForeignKey("dbo.TaskAttachments", "TaskId", "dbo.WorkTasks");
            DropForeignKey("dbo.WorkTasks", "AssignedTo", "dbo.Users");
            DropForeignKey("dbo.Issues", "ReportedBy", "dbo.Users");
            DropForeignKey("dbo.IssueComments", "UserId", "dbo.Users");
            DropForeignKey("dbo.IssueComments", "IssueId", "dbo.Issues");
            DropForeignKey("dbo.Issues", "AssignedTo", "dbo.Users");
            DropIndex("dbo.TeamMembers", "IX_TeamMembers_TeamId_UserId");
            DropIndex("dbo.Roles", "IX_Roles_RoleName");
            DropIndex("dbo.Notifications", new[] { "UserId" });
            DropIndex("dbo.Messages", new[] { "SenderId" });
            DropIndex("dbo.Messages", new[] { "ConversationId" });
            DropIndex("dbo.ConversationMembers", "IX_ConversationMembers_ConversationId_UserId");
            DropIndex("dbo.TaskComments", new[] { "UserId" });
            DropIndex("dbo.TaskComments", new[] { "TaskId" });
            DropIndex("dbo.TaskAttachments", new[] { "UploadedBy" });
            DropIndex("dbo.TaskAttachments", new[] { "TaskId" });
            DropIndex("dbo.WorkTasks", new[] { "AssignedTo" });
            DropIndex("dbo.WorkTasks", new[] { "CreatedBy" });
            DropIndex("dbo.IssueComments", new[] { "UserId" });
            DropIndex("dbo.IssueComments", new[] { "IssueId" });
            DropIndex("dbo.Issues", new[] { "AssignedTo" });
            DropIndex("dbo.Issues", new[] { "ReportedBy" });
            DropIndex("dbo.Users", new[] { "RoleId" });
            DropIndex("dbo.Users", "IX_Users_Email");
            DropIndex("dbo.ActivityLogs", new[] { "UserId" });
            DropTable("dbo.Teams");
            DropTable("dbo.TeamMembers");
            DropTable("dbo.Roles");
            DropTable("dbo.Notifications");
            DropTable("dbo.Messages");
            DropTable("dbo.Conversations");
            DropTable("dbo.ConversationMembers");
            DropTable("dbo.TaskComments");
            DropTable("dbo.TaskAttachments");
            DropTable("dbo.WorkTasks");
            DropTable("dbo.IssueComments");
            DropTable("dbo.Issues");
            DropTable("dbo.Users");
            DropTable("dbo.ActivityLogs");
        }
    }
}
