namespace ELOPosta.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Documents",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Envelope_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Envelopes", t => t.Envelope_Id)
                .Index(t => t.Envelope_Id);
            
            CreateTable(
                "dbo.EnvelopeAttributes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MPValue = c.String(),
                        Description = c.String(),
                        Active = c.Boolean(nullable: false),
                        EnvelopeAttributeType_Id = c.Int(),
                        EnvelopeAttribute_Id = c.Int(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EnvelopeAttributeTypes", t => t.EnvelopeAttributeType_Id)
                .ForeignKey("dbo.EnvelopeAttributes", t => t.EnvelopeAttribute_Id)
                .Index(t => t.EnvelopeAttributeType_Id)
                .Index(t => t.EnvelopeAttribute_Id);
            
            CreateTable(
                "dbo.EnvelopeAttributeTypes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        MPTypeName = c.String(),
                        Description = c.String(),
                        Required = c.Boolean(nullable: false),
                        ExclusiveSelect = c.Boolean(nullable: false),
                        Active = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Envelopes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Efj = c.String(),
                        EnvelopeDate = c.DateTime(nullable: false),
                        EfjDate = c.DateTime(nullable: false),
                        EnvelopeStatus = c.Int(nullable: false),
                        TrackNo = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Tariffs",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Version = c.String(),
                        ValidFrom = c.DateTime(nullable: false),
                        ValidUntil = c.DateTime(nullable: false),
                        Price = c.Single(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Documents", "Envelope_Id", "dbo.Envelopes");
            DropForeignKey("dbo.EnvelopeAttributes", "EnvelopeAttribute_Id", "dbo.EnvelopeAttributes");
            DropForeignKey("dbo.EnvelopeAttributes", "EnvelopeAttributeType_Id", "dbo.EnvelopeAttributeTypes");
            DropIndex("dbo.EnvelopeAttributes", new[] { "EnvelopeAttribute_Id" });
            DropIndex("dbo.EnvelopeAttributes", new[] { "EnvelopeAttributeType_Id" });
            DropIndex("dbo.Documents", new[] { "Envelope_Id" });
            DropTable("dbo.Tariffs");
            DropTable("dbo.Envelopes");
            DropTable("dbo.EnvelopeAttributeTypes");
            DropTable("dbo.EnvelopeAttributes");
            DropTable("dbo.Documents");
        }
    }
}
