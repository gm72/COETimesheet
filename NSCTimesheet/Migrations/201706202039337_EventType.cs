namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class EventType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "EventType", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Events", "EventType");
        }
    }
}