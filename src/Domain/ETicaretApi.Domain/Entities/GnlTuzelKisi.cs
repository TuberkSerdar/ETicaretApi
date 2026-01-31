using ETicaretApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class GnlTuzelKisi
    {
        public string KisiId { get; set; }
        public string Unvan { get; set; }
        public string VergiDaieId { get; set; }
        public string VergiNo { get; set; }
        public bool VergiAktif { get; set; }    

        public GnlKisi Kisi { get; set; }
    }
}
