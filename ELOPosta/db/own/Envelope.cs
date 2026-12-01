using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.db.own
{
    /// <summary>
    /// Envelope status
    /// </summary>
    public enum EnvelopeStatus { Prepared, Post, SentConfirmed }

    /// <summary>
    /// Interface defined envelope
    /// The Link between EFJ and Documents
    /// </summary>
    public class Envelope
    {
        public Envelope()
        {
            Documents = new HashSet<Document>();
            EfjAttributes = new HashSet<EnvelopeAttribute>();
        }

        [Key] public int Id { get; set; }
        [JsonIgnore] public ICollection<Document> Documents { get; set; }
        public string Efj { get; set; }
        public DateTime EnvelopeDate { get; set; }
        public DateTime EfjDate { get; set; }
        public EnvelopeStatus EnvelopeStatus { get; set; }
        public string TrackNo { get; set; }
        [JsonIgnore] public ICollection<EnvelopeAttribute> EfjAttributes { get; set; }
        [MaxLength(8000)]
        public string TextAttributes { get; set; }
    }
}
