namespace VehicleRentalSystemFinal.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCustomCodesToAllModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "CustomerCode", c => c.String());
            AddColumn("dbo.Rentals", "RentalCode", c => c.String());
            AddColumn("dbo.Vehicles", "VehicleCode", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Vehicles", "VehicleCode");
            DropColumn("dbo.Rentals", "RentalCode");
            DropColumn("dbo.Customers", "CustomerCode");
        }
    }
}
