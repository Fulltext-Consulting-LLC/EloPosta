namespace ELOPosta.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class cant_remember : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documents", "ExtSystem", c => c.String(maxLength: 6));
            AddColumn("dbo.Documents", "ExtId", c => c.String(maxLength: 30));
            AddColumn("dbo.Documents", "Status", c => c.Int(nullable: false));
            CreateIndex("dbo.Documents", "ExtSystem");
            CreateIndex("dbo.Documents", "ExtId");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Documents", new[] { "ExtId" });
            DropIndex("dbo.Documents", new[] { "ExtSystem" });
            DropColumn("dbo.Documents", "Status");
            DropColumn("dbo.Documents", "ExtId");
            DropColumn("dbo.Documents", "ExtSystem");
        }
    }
}
