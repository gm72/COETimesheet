namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class revert : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Events", "ActualDate");
        }

        public override void Down()
        {
            AddColumn("dbo.Events", "ActualDate", c => c.DateTime(nullable: false));
        }
    }
}