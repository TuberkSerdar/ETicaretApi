using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class BaseEntity
    {
   
        public string Olusturan { get; set; }
        public string Guncelleyen { get; set; }
        public DateTime? Olusturma { get; set; }
        public DateTime? Guncelleme { get; set; }
        public bool Silindimi { get; set; }
        public DateTime? Silinme { get; set; }
    }
}
