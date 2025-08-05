namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class actualdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "ActualDate", c => c.DateTime(nullable: false));
            DropColumn("dbo.Events", "Date");
        }

        public override void Down()
        {
            AddColumn("dbo.Events", "Date", c => c.DateTime(nullable: false));
            DropColumn("dbo.Events", "ActualDate");
        }
    }
}