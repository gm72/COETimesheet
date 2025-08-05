namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class hoursWorked : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Events", "HoursWorked", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            DropColumn("dbo.Events", "HoursWorked");
        }
    }
}