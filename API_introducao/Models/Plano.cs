using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace API_introducao.Models
{
    [Table("plano")]
    public class Plano
    {
        [Key]
        public int Id_plano { get; set; }
        public string Descricao { get; set; }
        public double ValorSugerido { get; set; }
        public bool Atv { get; set; }
    }
}
