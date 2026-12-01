using ELOPosta.db.own;
using log4net;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Entity.Validation;

namespace ELOPosta.db
{
    public class EloPostaContext : DbContext
    {
        public EloPostaContext() : base("ELOPosta.db.EloPostaContext")
        {
            AppDomain.CurrentDomain.SetData("DataDirectory", System.IO.Directory.GetCurrentDirectory());
        }

        public virtual DbSet<EnvelopeAttributeType> EnvelopeAttributeTypes { get; set; }
        public virtual DbSet<EnvelopeAttribute> EnvelopeAttributes { get; set; }
        public DbSet<Envelope> Envelopes { get; set; }
        public DbSet<Tariff> Tariffes { get; set; }
        public DbSet<Document> Documents { get; set; }
    }
}
