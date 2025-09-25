namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class OrganizerDbDroped : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Notifications", "OrganizerId", "dbo.Organizers");
            DropIndex("dbo.Notifications", new[] { "OrganizerId" });
            DropColumn("dbo.Notifications", "OrganizerId");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Notifications", "OrganizerId", c => c.Int(nullable: false));
            CreateIndex("dbo.Notifications", "OrganizerId");
            AddForeignKey("dbo.Notifications", "OrganizerId", "dbo.Organizers", "Id", cascadeDelete: true);
        }
    }
}
