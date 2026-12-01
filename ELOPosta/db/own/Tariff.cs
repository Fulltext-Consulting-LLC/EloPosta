using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.db.own
{
    public class Tariff
    {
        [Key] public int Id { get; set; }
        public string Version { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime ValidUntil { get; set; }
        public float Price { get; set; }
    }
}
