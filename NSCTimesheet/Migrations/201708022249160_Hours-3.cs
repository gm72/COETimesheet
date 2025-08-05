namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Hours3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Hours", "DateApproved", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Hours", "DateApproved");
        }
    }
}