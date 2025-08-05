namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetStartTimerevert : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Timesheets", "StartTime");
            DropColumn("dbo.Timesheets", "StartTimeValue");
        }

        public override void Down()
        {
            AddColumn("dbo.Timesheets", "StartTimeValue", c => c.String(nullable: false));
            AddColumn("dbo.Timesheets", "StartTime", c => c.DateTime());
        }
    }
}