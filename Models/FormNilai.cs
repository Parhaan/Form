using System.ComponentModel.DataAnnotations;

namespace SekolahProject.Models
{
    public class FormNilai
    {
        public int Id { get; set; }
        public string NomorIjazah { get; set; } = string.Empty;
        public double NilaiMatematika { get; set; }
        public double NilaiIPS { get; set; }
        public double NilaiIPA { get; set; }

        // Relasi
        public List<FormDetail>? FormDetails { get; set; }
    }
}