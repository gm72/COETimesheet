namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetinit : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Timesheets",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    DateWorked = c.DateTime(nullable: false),
                    TimeIn = c.Int(nullable: false),
                    TimeOut = c.Int(nullable: false),
                    EventType = c.String(),
                    Comments = c.String(),
                })
                .PrimaryKey(t => t.Id);
        }

        public override void Down()
        {
            DropTable("dbo.Timesheets");
        }
    }
}