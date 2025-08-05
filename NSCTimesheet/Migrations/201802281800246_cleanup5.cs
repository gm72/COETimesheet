namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class cleanup5 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "HireDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.AspNetUsers", "TermDate", c => c.DateTime(nullable: false));
        }

        public override void Down()
        {
        }
    }
}