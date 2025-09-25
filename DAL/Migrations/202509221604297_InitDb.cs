namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitDb : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Events",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Description = c.String(),
                        EventDate = c.DateTime(nullable: false),
                        Location = c.String(),
                        MaxParticipants = c.Int(nullable: false),
                        OrganizerId = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Organizers", t => t.OrganizerId, cascadeDelete: true)
                .Index(t => t.OrganizerId);
            
            CreateTable(
                "dbo.Organizers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Email = c.String(),
                        ContactInfo = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Registrations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EventId = c.Int(nullable: false),
                        ParticipantId = c.Int(nullable: false),
                        RegistrationDate = c.DateTime(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Events", t => t.EventId, cascadeDelete: true)
                .ForeignKey("dbo.Participants", t => t.ParticipantId, cascadeDelete: true)
                .Index(t => t.EventId)
                .Index(t => t.ParticipantId);
            
            CreateTable(
                "dbo.Participants",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Email = c.String(),
                        Phone = c.String(),
                        RegistrationDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Notifications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(),
                        Message = c.String(),
                        SentDate = c.DateTime(nullable: false),
                        RecipientEmail = c.String(),
                        IsSent = c.Boolean(nullable: false),
                        EventId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Events", t => t.EventId, cascadeDelete: true)
                .Index(t => t.EventId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Notifications", "EventId", "dbo.Events");
            DropForeignKey("dbo.Registrations", "ParticipantId", "dbo.Participants");
            DropForeignKey("dbo.Registrations", "EventId", "dbo.Events");
            DropForeignKey("dbo.Events", "OrganizerId", "dbo.Organizers");
            DropIndex("dbo.Notifications", new[] { "EventId" });
            DropIndex("dbo.Registrations", new[] { "ParticipantId" });
            DropIndex("dbo.Registrations", new[] { "EventId" });
            DropIndex("dbo.Events", new[] { "OrganizerId" });
            DropTable("dbo.Notifications");
            DropTable("dbo.Participants");
            DropTable("dbo.Registrations");
            DropTable("dbo.Organizers");
            DropTable("dbo.Events");
        }
    }
}
