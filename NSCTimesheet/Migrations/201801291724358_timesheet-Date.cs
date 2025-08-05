namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetDate : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Timesheets", "Date", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "Date", c => c.String());
        }
    }
}