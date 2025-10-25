using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("psy")]
    public class Pies
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("idOsoby")]
        [ForeignKey("Osoba")]
        public int IdOsoby { get; set; }

        [Column("idOjca")]
        [ForeignKey("psy")]
        public int IdOjca { get; set; }

        [Column("idMatki")]
        [ForeignKey("psy")]
        public int IdMatki { get; set; }

        [Column("imie")]
        [Required]
        [StringLength(100)]
        public string Imie { get; set; } = string.Empty;

        [Column("plec")]
        [ForeignKey("plcie")]
        public int Plec { get; set; } // 1 - samiec, 2 - samica // osobna tabela plcie

        [Column("rasa")]
        [ForeignKey("rasy")]
        public int Rasa { get; set; } // osobna tabela rasy

        [Column("dataUrodzenia")]
        public DateTime DataUrodzenia { get; set; }

        [Column("numerRejestracyjny")]
        public int NumerRejestracyjny { get; set; }

        // --- Nowe kolumny ---

        [Column("numerMikroczipa")]
        [StringLength(50)]
        public string? NumerMikroczipa { get; set; }

        [Column("tatuaz")]
        [StringLength(50)]
        public string? Tatuaz { get; set; }

        [Column("hodowla")]
        [StringLength(150)]
        public string? Hodowla { get; set; }

        [Column("krajPochodzenia")]
        [StringLength(100)]
        public string? KrajPochodzenia { get; set; }

        [Column("masc")]
        [StringLength(100)]
        public string? Masc { get; set; }

        [Column("wzrostCm")]
        public double? WzrostCm { get; set; }

        [Column("wagaKg")]
        public double? WagaKg { get; set; }

        [Column("typSiersci")]
        [ForeignKey("typySiersci")]
        public int? TypSiersci { get; set; } // osobna tabela typySiersci

        [Column("znakiSzczegolne")]
        [StringLength(500)]
        public string? ZnakiSzczegolne { get; set; }

        [Column("zdjeciePsa")]
        public byte[]? ZdjeciePsa { get; set; } // przechowywane jako BLOB (opcjonalne)

        [Column("uwagi")]
        [StringLength(1000)]
        public string? Uwagi { get; set; }
    }
}
