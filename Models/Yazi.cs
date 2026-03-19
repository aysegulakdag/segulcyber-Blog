using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models 
{
    public class Yazi
    {
        [Key] 
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık alanı boş bırakılamaz!")]
        [MaxLength(200)]
        public string Baslik { get; set; }

        [MaxLength(500)]
        public string Ozet { get; set; }

        [Required(ErrorMessage = "İçerik alanı boş bırakılamaz!")]
        public string Icerik { get; set; }

        public string Kategori { get; set; }
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellenmeTarihi { get; set; }

        public bool YayindaMi { get; set; } = true;
    }
}