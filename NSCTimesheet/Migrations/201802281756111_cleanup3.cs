namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class cleanup3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "HireDate", c => c.DateTime(nullable: true));
            AddColumn("dbo.AspNetUsers", "TermDate", c => c.DateTime(nullable: true));
        }

        public override void Down()
        {
        }
    }
}