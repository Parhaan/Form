using System.ComponentModel.DataAnnotations;

namespace SekolahProject.Models
{
    public class Mahasiswa
    {
        public int Id { get; set; }
        [Required]
        public string Nama { get; set; } = string.Empty;
        [Required]
        public string Nim { get; set; } = string.Empty;
        
        // Relasi (Optional untuk navigasi)
        public List<FormDetail>? FormDetails { get; set; }
    }
}