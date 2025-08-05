namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class userhiredate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AspNetUsers", "HireDate", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.AspNetUsers", "HireDate");
        }
    }
}