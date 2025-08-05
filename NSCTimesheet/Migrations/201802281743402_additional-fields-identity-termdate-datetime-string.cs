namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class additionalfieldsidentitytermdatedatetimestring : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AspNetUsers", "TermDate", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.AspNetUsers", "TermDate", c => c.DateTime(nullable: false));
        }
    }
}