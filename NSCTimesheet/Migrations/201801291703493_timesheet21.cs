namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheet21 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "Date", c => c.String());
            AddColumn("dbo.Timesheets", "In", c => c.String());
            AddColumn("dbo.Timesheets", "Out", c => c.String());
            AddColumn("dbo.Timesheets", "Type", c => c.Int(nullable: false));
            DropColumn("dbo.Timesheets", "DateWorked");
            DropColumn("dbo.Timesheets", "TimeIn");
            DropColumn("dbo.Timesheets", "TimeOut");
            DropColumn("dbo.Timesheets", "Event");
        }

        public override void Down()
        {
            AddColumn("dbo.Timesheets", "Event", c => c.Int(nullable: false));
            AddColumn("dbo.Timesheets", "TimeOut", c => c.String());
            AddColumn("dbo.Timesheets", "TimeIn", c => c.String());
            AddColumn("dbo.Timesheets", "DateWorked", c => c.DateTime(nullable: false));
            DropColumn("dbo.Timesheets", "Type");
            DropColumn("dbo.Timesheets", "Out");
            DropColumn("dbo.Timesheets", "In");
            DropColumn("dbo.Timesheets", "Date");
        }
    }
}