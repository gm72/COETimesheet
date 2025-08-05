namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class cleanUp : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Timesheets", "OtherIn");
            DropColumn("dbo.Timesheets", "OtherOut");
        }

        public override void Down()
        {
        }
    }
}