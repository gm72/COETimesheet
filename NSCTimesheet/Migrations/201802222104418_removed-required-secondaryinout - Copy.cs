namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class removedrequiredsecondaryinout : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Timesheets", "LunchOut", c => c.String());
            AlterColumn("dbo.Timesheets", "LunchIn", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "LunchIn", c => c.String(nullable: false));
            AlterColumn("dbo.Timesheets", "LunchOut", c => c.String(nullable: false));
        }
    }
}