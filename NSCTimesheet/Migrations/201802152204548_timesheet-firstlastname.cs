namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetfirstlastname : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "FirstName", c => c.String());
            AddColumn("dbo.Timesheets", "LastName", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "LastName");
            DropColumn("dbo.Timesheets", "FirstName");
        }
    }
}