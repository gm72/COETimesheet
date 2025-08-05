namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ftestring1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "FTE", c => c.String());
            AlterColumn("dbo.AspNetUsers", "ScheduledHours", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "ScheduledHours", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.AspNetUsers", "FTE", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}