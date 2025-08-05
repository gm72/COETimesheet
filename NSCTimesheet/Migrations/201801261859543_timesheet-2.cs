namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheet2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "Event", c => c.Int(nullable: false));
            AlterColumn("dbo.Timesheets", "TimeIn", c => c.String());
            AlterColumn("dbo.Timesheets", "TimeOut", c => c.String());
            DropColumn("dbo.Timesheets", "EventType");
        }

        public override void Down()
        {
            AddColumn("dbo.Timesheets", "EventType", c => c.String());
            AlterColumn("dbo.Timesheets", "TimeOut", c => c.Int(nullable: false));
            AlterColumn("dbo.Timesheets", "TimeIn", c => c.Int(nullable: false));
            DropColumn("dbo.Timesheets", "Event");
        }
    }
}