using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models
{
    [Table("LISTA_ESPERA")]
    public class ListaEsperaTajamar
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("idListaEspera")]
        public int IdListaEspera { get; set; }

        [Column("idViaje")]
        public int IdViaje { get; set; }

        [Column("idUsuario")]
        public int IdUsuario { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("fechaAlta")]
        public DateTime FechaAlta { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("estado")]
        [StringLength(20)]
        public string Estado { get; set; } = null!;
    }
}
