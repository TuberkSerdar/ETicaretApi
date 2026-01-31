using ETicaretApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class OtsKrediDetay
    {
        public string KrediDetayId { get; set; }
        
        public OtsKredi GnlKisi { get; set; }
        public decimal Tutar { get; set; }
        public OtsKredi OtsKredi { get; set; }
        public decimal BorcAlacak { get; set; }
        
        public int TaksitNo { get; set; }

        public OtsKrediDetayTaksitOdemeTip TaksitOdemeTip { get; set; }

        public OtsKrediDetayTaksitDurum OtsKrediDetayTaksitDurum { get; set; }
        
    }
}
