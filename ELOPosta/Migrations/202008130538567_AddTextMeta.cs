namespace ELOPosta.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTextMeta : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Documents", "SourceMeta", c => c.String());
            AddColumn("dbo.Envelopes", "TextAttributes", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Envelopes", "TextAttributes");
            DropColumn("dbo.Documents", "SourceMeta");
        }
    }
}
