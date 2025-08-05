namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class current : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Timesheets", "TimeWorked");
        }

        public override void Down()
        {
            AddColumn("dbo.Timesheets", "TimeWorked", c => c.Time(precision: 7));
        }
    }
}