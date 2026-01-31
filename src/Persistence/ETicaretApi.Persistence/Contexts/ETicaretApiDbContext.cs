
using ETicaretApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretApi.Persistence.Contexts
{
    public class ETicaretApiDbContext : DbContext
    {
        public ETicaretApiDbContext(DbContextOptions options) : base(options)
        {
        }

      public DbSet<GnlKisi> GnlKisi { get; set; }
        public DbSet<GnlGercekKisi> GnlGercekKisi { get; set; }
        public DbSet<GnlTuzelKisi> GnlTuzelKisi { get; set; }
        public DbSet<GnlFirma> GnlFirma { get; set; }
        public DbSet<OtsOrtak> OtsOrtak { get; set; }
        public DbSet<OtsKredi> OtsKredi { get; set; }
        public DbSet<OtsKrediDetay> OtsKrediDetay { get; set; }

    }
}
