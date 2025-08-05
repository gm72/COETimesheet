namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class ApprovedApprover : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "Approved", c => c.Boolean(nullable: false));
            AddColumn("dbo.Events", "Approver", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Events", "Approver");
            DropColumn("dbo.Events", "Approved");
        }
    }
}