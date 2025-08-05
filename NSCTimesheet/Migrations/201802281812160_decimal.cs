namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class _decimal : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "FTE", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.AspNetUsers", "ScheduledHours", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "ScheduledHours", c => c.Int(nullable: false));
            AlterColumn("dbo.AspNetUsers", "FTE", c => c.Int(nullable: false));
        }
    }
}