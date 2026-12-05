namespace VehicleRentalSystemFinal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RenameAdminFullNameToUsername : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Admins", "Username", c => c.String());
            DropColumn("dbo.Admins", "FullName");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Admins", "FullName", c => c.String());
            DropColumn("dbo.Admins", "Username");
        }
    }
}
