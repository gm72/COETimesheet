namespace NSCToday.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class Hours2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Hours", "HoursWorked", c => c.String());
        }

        public override void Down()
        {
            AlterColumn("dbo.Hours", "HoursWorked", c => c.Int(nullable: false));
        }
    }
}