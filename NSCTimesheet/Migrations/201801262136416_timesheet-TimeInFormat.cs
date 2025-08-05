namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetTimeInFormat : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Timesheets", "TimeIn", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "TimeIn", c => c.String());
        }
    }
}