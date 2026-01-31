using ETicaretApi.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Domain.Entities
{
    public class GnlGercekKisi
    {
        public string KisiId { get; set; }
        public string TcKimlikNo { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string AnneAdi { get; set; }
        public string BabaAdi { get; set; }
        public string DogumYeri { get; set; }
        public GnlKisiCinsiyet Cinsiyet { get; set; }

        public GnlKisi Kisi { get; set; }



    }
}
