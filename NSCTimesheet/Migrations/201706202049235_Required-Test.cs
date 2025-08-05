namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class RequiredTest : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Events", "Title", c => c.String(nullable: false));
        }

        public override void Down()
        {
            AlterColumn("dbo.Events", "Title", c => c.String());
        }
    }
}