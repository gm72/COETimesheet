namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class accesscontrolmanager : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.AccessControls", "Manager", c => c.String(maxLength: 10));
        }

        public override void Down()
        {
            DropColumn("dbo.AccessControls", "Manager");
        }
    }
}