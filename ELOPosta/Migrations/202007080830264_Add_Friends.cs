namespace ELOPosta.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_Friends : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id", "dbo.EnvelopeAttributes");
            DropIndex("dbo.EnvelopeAttributes", new[] { "EnvelopeAttribute_Id" });
            CreateTable(
                "dbo.EnvelopeAttributeEnvelopeAttributes",
                c => new
                    {
                        EnvelopeAttribute_Id = c.Int(nullable: false),
                        EnvelopeAttribute_Id1 = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.EnvelopeAttribute_Id, t.EnvelopeAttribute_Id1 })
                .ForeignKey("dbo.EnvelopeAttributes", t => t.EnvelopeAttribute_Id)
                .ForeignKey("dbo.EnvelopeAttributes", t => t.EnvelopeAttribute_Id1)
                .Index(t => t.EnvelopeAttribute_Id)
                .Index(t => t.EnvelopeAttribute_Id1);
            
            DropColumn("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id");
        }
        
        public override void Down()
        {
            AddColumn("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id", c => c.Int());
            DropForeignKey("dbo.EnvelopeAttributeEnvelopeAttributes", "EnvelopeAttribute_Id1", "dbo.EnvelopeAttributes");
            DropForeignKey("dbo.EnvelopeAttributeEnvelopeAttributes", "EnvelopeAttribute_Id", "dbo.EnvelopeAttributes");
            DropIndex("dbo.EnvelopeAttributeEnvelopeAttributes", new[] { "EnvelopeAttribute_Id1" });
            DropIndex("dbo.EnvelopeAttributeEnvelopeAttributes", new[] { "EnvelopeAttribute_Id" });
            DropTable("dbo.EnvelopeAttributeEnvelopeAttributes");
            CreateIndex("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id");
            AddForeignKey("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id", "dbo.EnvelopeAttributes", "Id");
        }
    }
}
