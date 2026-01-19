using Microsoft.EntityFrameworkCore;
using SekolahProject.Models;

namespace SekolahProject.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Mendaftarkan tabel
        public DbSet<Mahasiswa> Mahasiswas { get; set; }
        public DbSet<FormNilai> FormNilais { get; set; }
        public DbSet<FormDetail> FormDetails { get; set; }

        // Disini kita isi data manual (Seeding)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Isi Data Mahasiswa
            modelBuilder.Entity<Mahasiswa>().HasData(
                new Mahasiswa { Id = 1, Nama = "Parhan Si Ketua", Nim = "12345678" }
            );

            // 2. Isi Data Form Nilai
            modelBuilder.Entity<FormNilai>().HasData(
                new FormNilai { 
                    Id = 1, 
                    NomorIjazah = "IJZ-2026-BDG", 
                    NilaiMatematika = 90, 
                    NilaiIPA = 85, 
                    NilaiIPS = 88 
                }
            );

            // 3. Isi Data Form Detail (Menghubungkan keduanya)
            modelBuilder.Entity<FormDetail>().HasData(
                new FormDetail { 
                    Id = 1, 
                    MahasiswaId = 1,    // FK ke Mahasiswa ID 1
                    FormNilaiId = 1,    // FK ke FormNilai ID 1
                    TanggalInput = DateTime.Now 
                }
            );
        }
    }
}