namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheet3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "ScheduleTime", c => c.Time(precision: 7));
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "ScheduleTime");
        }
    }
}