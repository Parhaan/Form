using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SekolahProject.Data;
using SekolahProject.Models;

namespace SekolahProject.Controllers
{
    public class MahasiswaController : Controller
    {
        private readonly AppDbContext _context;

        public MahasiswaController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Tampilkan Form Input
        public IActionResult Index()
        {
            return View();
        }

        // 2. Proses Simpan Data (POST)
        [HttpPost]
        public async Task<IActionResult> Create(FormDetail inputan)
        {
            if (ModelState.IsValid)
            {
                // Set tanggal otomatis
                inputan.TanggalInput = DateTime.Now;

                // Simpan ke database (EF Core otomatis simpan Mahasiswa & FormNilai karena relasi)
                _context.Add(inputan);
                await _context.SaveChangesAsync();

                // Lempar ke halaman Sukses bawa datanya
                return View("Sukses", inputan);
            }
            return View("Index", inputan);
        }
    }
}