namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetModel : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Timesheets", "In", c => c.String(nullable: false));
            AlterColumn("dbo.Timesheets", "Out", c => c.String(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "Out", c => c.String());
            AlterColumn("dbo.Timesheets", "In", c => c.String());
        }
    }
}