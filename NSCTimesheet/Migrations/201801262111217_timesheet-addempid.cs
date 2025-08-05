namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetaddempid : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "EmpID", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "EmpID");
        }
    }
}