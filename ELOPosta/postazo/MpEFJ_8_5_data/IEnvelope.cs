using ELOPosta.db.own;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ELOPosta.postazo.MpEFJ_8_5_data
{
    public interface IEnvelope
    {
        bool Validate(List<EfjValidationError> errors);
        ICollection<EnvelopeAttribute> AllAttributes { get; }
    }
}
