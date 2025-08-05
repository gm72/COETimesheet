namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class removedevents : DbMigration
    {
        public override void Up()
        {
            DropTable("dbo.Events");
        }

        public override void Down()
        {
            CreateTable(
                "dbo.Events",
                c => new
                {
                    EventsId = c.Int(nullable: false, identity: true),
                    Title = c.String(nullable: false),
                    Start = c.DateTime(nullable: false),
                    End = c.DateTime(nullable: false),
                    Description = c.String(),
                    IsAllDay = c.Boolean(nullable: false),
                    Recurrence = c.String(),
                    RecurrenceRule = c.String(),
                    RecurrenceException = c.String(),
                    StartTimezone = c.String(),
                    EndTimezone = c.String(),
                    EmpID = c.String(),
                    EventType = c.Int(nullable: false),
                    StatusCode = c.Int(nullable: false),
                    SubmissionId = c.String(),
                })
                .PrimaryKey(t => t.EventsId);
        }
    }
}