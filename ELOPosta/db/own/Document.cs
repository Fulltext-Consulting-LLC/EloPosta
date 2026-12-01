using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.db.own
{
    public class Document
    {
        //public Document()
        //{
        //    SourceMeta = new Dictionary<string, string>();
        //}

        [Key] public int Id { get; set; }
        [MinLength(3), MaxLength(6), Index]
        public string ExtSystem { get; set; }
        [MinLength(1), MaxLength(30), Index]
        public string ExtId { get; set; }
        [MaxLength(8000)]
        public string SourceMeta { get; set; }
        public EnvelopeStatus Status { get; set; }
        [JsonIgnore]
        public virtual Envelope Envelope { get; set; }
    }
}
