namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class lunchinout : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "LunchOut", c => c.String(nullable: false));
            AddColumn("dbo.Timesheets", "LunchIn", c => c.String(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "LunchIn");
            DropColumn("dbo.Timesheets", "LunchOut");
        }
    }
}