namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class accesscontrolfirstlastnameattr : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.AccessControls", "Employee", c => c.String(maxLength: 10));
        }

        public override void Down()
        {
            AlterColumn("dbo.AccessControls", "Employee", c => c.String());
        }
    }
}