namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class date : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "Date", c => c.DateTime(nullable: false));
            DropColumn("dbo.Events", "ClockIn");
            DropColumn("dbo.Events", "LunchOut");
            DropColumn("dbo.Events", "LunchIn");
            DropColumn("dbo.Events", "ClockOut");
        }

        public override void Down()
        {
            AddColumn("dbo.Events", "ClockOut", c => c.DateTime(nullable: false));
            AddColumn("dbo.Events", "LunchIn", c => c.DateTime(nullable: false));
            AddColumn("dbo.Events", "LunchOut", c => c.DateTime(nullable: false));
            AddColumn("dbo.Events", "ClockIn", c => c.DateTime(nullable: false));
            DropColumn("dbo.Events", "Date");
        }
    }
}