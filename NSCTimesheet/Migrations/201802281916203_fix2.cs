namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class fix2 : DbMigration
    {
        public override void Up()
        {
            //DropColumn("dbo.AspNetUsers", "HireDate");
            //DropColumn("dbo.AspNetUsers", "TermDate");
        }

        public override void Down()
        {
            AddColumn("dbo.AspNetUsers", "TermDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AspNetUsers", "HireDate", c => c.DateTime(nullable: false));
        }
    }
}