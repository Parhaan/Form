using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SekolahProject.Models
{
    public class FormDetail
    {
        public int Id { get; set; }

        // FK ke Mahasiswa
        public int MahasiswaId { get; set; }
        [ForeignKey("MahasiswaId")]
        public Mahasiswa? Mahasiswa { get; set; }

        // FK ke FormNilai
        public int FormNilaiId { get; set; }
        [ForeignKey("FormNilaiId")]
        public FormNilai? FormNilai { get; set; }
        
        // Tambahan info lain jika perlu, misal tanggal input
        public DateTime TanggalInput { get; set; } = DateTime.Now;
    }
}