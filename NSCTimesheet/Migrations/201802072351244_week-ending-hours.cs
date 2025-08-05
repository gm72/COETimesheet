namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class weekendinghours : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Hours", "WeekEnding", c => c.String());
        }

        public override void Down()
        {
            DropColumn("dbo.Hours", "WeekEnding");
        }
    }
}