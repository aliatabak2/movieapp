using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieApp.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Film adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Film adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Film Adı")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Vizyon Tarihi")]
        [DataType(DataType.Date)]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Tür alanı zorunludur.")]
        [StringLength(50)]
        [Display(Name = "Tür")]
        public string Genre { get; set; } = string.Empty;

        [Range(1, 1000)]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        [Display(Name = "Fiyat")]
        public decimal Price { get; set; }

        [Display(Name = "Afiş Resmi URL")]
        [Url(ErrorMessage = "Geçerli bir URL giriniz.")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Açıklama")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }
    }
}
