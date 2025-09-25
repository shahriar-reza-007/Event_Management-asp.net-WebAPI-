namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class notificationDB1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Notifications", "OrganizerId", c => c.Int(nullable: false));
            CreateIndex("dbo.Notifications", "OrganizerId");
            AddForeignKey("dbo.Notifications", "OrganizerId", "dbo.Organizers", "Id", cascadeDelete: false);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Notifications", "OrganizerId", "dbo.Organizers");
            DropIndex("dbo.Notifications", new[] { "OrganizerId" });
            DropColumn("dbo.Notifications", "OrganizerId");
        }
    }
}
