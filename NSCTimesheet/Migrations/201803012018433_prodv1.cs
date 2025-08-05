namespace NSCToday.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class prodv1 : DbMigration
    {
        public override void Up()
        {
            //AddColumn("dbo.AccessControls", "Manager", c => c.String(maxLength: 10));
            //AddColumn("dbo.AspNetUsers", "FTE", c => c.String());
            //AddColumn("dbo.AspNetUsers", "ScheduledHours", c => c.String());
            //AlterColumn("dbo.Timesheets", "Out", c => c.String(nullable: false));
            //AlterColumn("dbo.Timesheets", "LunchOut", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Timesheets", "LunchOut", c => c.String(nullable: false));
            AlterColumn("dbo.Timesheets", "Out", c => c.String());
            DropColumn("dbo.AspNetUsers", "ScheduledHours");
            DropColumn("dbo.AspNetUsers", "FTE");
            DropColumn("dbo.AccessControls", "Manager");
        }
    }
}
