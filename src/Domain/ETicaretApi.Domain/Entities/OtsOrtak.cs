using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class OtsOrtak : BaseEntity
    {

        public string OtsOrtakId { get; set; }
        public ICollection<GnlFirma>? Firma { get; set; }
        public ICollection<OtsKredi>? Ortak { get; set; }
        public GnlKisi GnlKisi { get; set; }
        public string OrtakNo { get; set; }
        public bool AKtifMi { get; set; }
     


    }
}
