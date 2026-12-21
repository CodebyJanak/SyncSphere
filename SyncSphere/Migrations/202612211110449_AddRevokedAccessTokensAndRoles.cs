namespace SyncSphere.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddRevokedAccessTokensAndRoles : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.RevokedAccessTokens",
                c => new
                    {
                        TokenHash = c.String(nullable: false, maxLength: 64),
                        ExpiresAtUtc = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.TokenHash)
                .Index(t => t.ExpiresAtUtc, name: "IX_RevokedAccessTokens_ExpiresAtUtc");

            Sql(@"
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Admin')
    INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Admin', N'Manages users, roles, teams, and platform-wide operations.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Manager')
    INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Manager', N'Manages assigned teams and their work.');
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleName = N'Employee')
    INSERT INTO dbo.Roles (RoleName, Description) VALUES (N'Employee', N'Uses assigned tasks and collaboration features.');
");
        }

        public override void Down()
        {
            DropIndex("dbo.RevokedAccessTokens", "IX_RevokedAccessTokens_ExpiresAtUtc");
            DropTable("dbo.RevokedAccessTokens");
        }
    }
}
