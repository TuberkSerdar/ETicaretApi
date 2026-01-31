using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class OtsKredi
    {
        public string KrediId { get; set; }
        public OtsOrtak Ortak { get; set; }
        public GnlKisi GnlKisi { get; set; }
        public decimal KrediTutar { get; set; }

        public int TaksitSayi { get; set; }
        public int VadeGun { get; set; }
        public bool AKtifMi { get; set; }
    }
}
