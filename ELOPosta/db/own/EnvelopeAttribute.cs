using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.db.own
{
    /// <summary>
    /// General class to store a single envelope attribute
    /// </summary>
    public class EnvelopeAttribute
    {
        /// <summary>
        /// public contructor
        /// </summary>
        public EnvelopeAttribute()
        {
            Friends = new HashSet<EnvelopeAttribute>();
            Enemies = new HashSet<EnvelopeAttribute>();
            Envelopes = new HashSet<Envelope>();
        }
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// Navigation property to Emvelope Attrive core typtes such as Size/Form, basiv and additional services
        /// </summary>
        public EnvelopeAttributeType EnvelopeAttributeType { get; set; }
        /// <summary>
        /// XML tag syntax!
        /// </summary>
        public string MPValue { get; set; }
        /// <summary>
        /// screen name
        /// </summary>
        public string Description { get; set; }
        /// <summary>
        /// True: Can be used by new envelopes
        /// </summary>
        public bool Active { get; set; }
        /// <summary>
        /// Envelope attributes, this attribute can be used with
        /// </summary>
        public ICollection<EnvelopeAttribute> Friends { get; set; }
        /// <summary>
        /// Envelope attributes this element cannot be used with
        /// </summary>
        public ICollection<EnvelopeAttribute> Enemies { get; set; }

        /// <summary>
        /// Navigation attribute
        /// </summary>
        public ICollection<Envelope> Envelopes { get; set; }

        /// <summary>
        /// The XML value
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return MPValue;
        }
    }
}
