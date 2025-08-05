namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class accesscontrolfirstlastname : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AccessControls", "FirstName", c => c.String());
            AddColumn("dbo.AccessControls", "LastName", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.AccessControls", "LastName");
            DropColumn("dbo.AccessControls", "FirstName");
        }
    }
}