namespace ELOPosta.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddMeta : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EnvelopeAttributeEnvelopes",
                c => new
                    {
                        EnvelopeAttribute_Id = c.Int(nullable: false),
                        Envelope_Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.EnvelopeAttribute_Id, t.Envelope_Id })
                .ForeignKey("dbo.EnvelopeAttributes", t => t.EnvelopeAttribute_Id, cascadeDelete: true)
                .ForeignKey("dbo.Envelopes", t => t.Envelope_Id, cascadeDelete: true)
                .Index(t => t.EnvelopeAttribute_Id)
                .Index(t => t.Envelope_Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EnvelopeAttributeEnvelopes", "Envelope_Id", "dbo.Envelopes");
            DropForeignKey("dbo.EnvelopeAttributeEnvelopes", "EnvelopeAttribute_Id", "dbo.EnvelopeAttributes");
            DropIndex("dbo.EnvelopeAttributeEnvelopes", new[] { "Envelope_Id" });
            DropIndex("dbo.EnvelopeAttributeEnvelopes", new[] { "EnvelopeAttribute_Id" });
            DropTable("dbo.EnvelopeAttributeEnvelopes");
        }
    }
}
