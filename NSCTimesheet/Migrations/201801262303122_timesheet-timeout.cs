namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheettimeout : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Timesheets", "TimeOut", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "TimeOut", c => c.String());
        }
    }
}