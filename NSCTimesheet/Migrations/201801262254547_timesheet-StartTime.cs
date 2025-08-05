namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetStartTime : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "StartTime", c => c.DateTime());
            AddColumn("dbo.Timesheets", "StartTimeValue", c => c.String(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "StartTimeValue");
            DropColumn("dbo.Timesheets", "StartTime");
        }
    }
}