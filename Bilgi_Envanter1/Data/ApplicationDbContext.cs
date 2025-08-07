using Bilgi_Envanter1.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Bilgi_Envanter1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Admin> Adminler { get; set; }
        public DbSet<Birim> Birimler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Depo> Depolar { get; set; }
        public DbSet<Kisi> Kisiler { get; set; }
        public DbSet<Konum> Konumlar { get; set; }
        public DbSet<Oem> Oemler { get; set; }
        public DbSet<OemLog> OemLoglari { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Kisi>()
                .HasOne(k => k.Birim)
                .WithMany()
                .HasForeignKey(k => k.BirimID)
                .OnDelete(DeleteBehavior.Restrict); // ❗Cascade değil, Restrict

            modelBuilder.Entity<Kisi>()
                .HasOne(k => k.Konum)
                .WithMany()
                .HasForeignKey(k => k.KonumID)
                .OnDelete(DeleteBehavior.Cascade); // ✅ Bu kalabilir
        }
    }
}
