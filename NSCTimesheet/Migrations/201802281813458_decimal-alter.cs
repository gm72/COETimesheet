namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class decimalalter : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "FTE", c => c.Decimal(nullable: false, precision: 18, scale: 1));
            AlterColumn("dbo.AspNetUsers", "ScheduledHours", c => c.Decimal(nullable: false, precision: 18, scale: 1));
        }

        public override void Down()
        {
        }
    }
}