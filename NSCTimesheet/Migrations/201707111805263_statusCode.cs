namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class statusCode : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "StatusCode", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Events", "StatusCode");
        }
    }
}