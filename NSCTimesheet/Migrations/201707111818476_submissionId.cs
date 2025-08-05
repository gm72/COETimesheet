namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class submissionId : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "SubmissionId", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Events", "SubmissionId");
        }
    }
}