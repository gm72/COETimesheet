namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Hours1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Hours", "SubmissionId", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.Hours", "SubmissionId", c => c.Int(nullable: false));
        }
    }
}