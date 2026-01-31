using ETicaretApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class GnlFirma : BaseEntity
    {
        public string FirmaId { get; set; }
        public string Adi { get; set; }
    
        public string UstFirmaId { get; set; }
        public bool AktifMi { get; set; }

        public ICollection<OtsOrtak> Ortak { get; set; }




    }
}
