using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.db.own
{
    /// <summary>
    /// Grouping of variable envelope attributes
    /// </summary>
    public class EnvelopeAttributeType
    {
        [Key]
        public int Id { get; set; }
        /// <summary>
        /// XML tag syntax!
        /// </summary>
        public string MPTypeName { get; set; }
        public string Description { get; set; }
        public bool Required { get; set; }
        public bool ExclusiveSelect { get; set; }
        public bool Active { get; set; }
    }
}
