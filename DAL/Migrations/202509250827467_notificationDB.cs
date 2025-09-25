namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class notificationDB : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Notifications", "Title", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Notifications", "Message", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.Notifications", "RecipientEmail", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Notifications", "RecipientEmail", c => c.String());
            AlterColumn("dbo.Notifications", "Message", c => c.String());
            AlterColumn("dbo.Notifications", "Title", c => c.String());
        }
    }
}
