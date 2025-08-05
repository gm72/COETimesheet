namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Hours : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Hours",
                c => new
                {
                    HoursId = c.Int(nullable: false, identity: true),
                    EventsId = c.Int(nullable: false),
                    SubmissionId = c.Int(nullable: false),
                    HoursWorked = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.HoursId);

            DropColumn("dbo.Events", "Approved");
            DropColumn("dbo.Events", "Approver");
            DropColumn("dbo.Events", "HoursWorked");
        }

        public override void Down()
        {
            AddColumn("dbo.Events", "HoursWorked", c => c.Int(nullable: false));
            AddColumn("dbo.Events", "Approver", c => c.String());
            AddColumn("dbo.Events", "Approved", c => c.Boolean(nullable: false));
            DropTable("dbo.Hours");
        }
    }
}