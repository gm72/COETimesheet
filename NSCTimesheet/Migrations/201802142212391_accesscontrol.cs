namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class accesscontrol : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.AccessControls",
                c => new
                {
                    AccessControlId = c.Int(nullable: false, identity: true),
                    Employee = c.String(),
                })
                .PrimaryKey(t => t.AccessControlId);
        }

        public override void Down()
        {
            DropTable("dbo.AccessControls");
        }
    }
}