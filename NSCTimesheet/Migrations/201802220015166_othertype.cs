namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class othertype : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "OtherType", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "OtherType");
        }
    }
}