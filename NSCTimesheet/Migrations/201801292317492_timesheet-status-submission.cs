namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class timesheetstatussubmission : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Timesheets", "StatusCode", c => c.Int(nullable: false));
            AddColumn("dbo.Timesheets", "SubmissionId", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Timesheets", "SubmissionId");
            DropColumn("dbo.Timesheets", "StatusCode");
        }
    }
}