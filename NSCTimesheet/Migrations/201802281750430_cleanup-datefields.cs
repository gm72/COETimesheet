namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class cleanupdatefields : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.AspNetUsers", "HireDate");
            DropColumn("dbo.AspNetUsers", "TermDate");
        }

        public override void Down()
        {
        }
    }
}