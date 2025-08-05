namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class additionalfieldsidentity : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "FTE", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "ScheduledHours", c => c.Int(nullable: false));
            AddColumn("dbo.AspNetUsers", "TermDate", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "TermDate");
            DropColumn("dbo.AspNetUsers", "ScheduledHours");
            DropColumn("dbo.AspNetUsers", "FTE");
        }
    }
}