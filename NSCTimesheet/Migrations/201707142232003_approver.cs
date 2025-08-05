namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class approver : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "Approver", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "Approver");
        }
    }
}