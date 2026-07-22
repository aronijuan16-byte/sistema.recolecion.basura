using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionResiduosMunicipal.Models
{
    [Table("alertas")]
    public class Alerta
    {

        [Key]
        [Column("id_alerta")]
        public int IdAlerta { get; set; }


        [Column("id_usuario")]
        public int IdUsuario { get; set; }


        [Column("id_camion")]
        public int IdCamion { get; set; }


        [Column("mensaje")]
        public string Mensaje { get; set; } = "";


        [Column("distancia_metros")]
        public decimal DistanciaMetros { get; set; }


        [Column("fecha_alerta")]
        public DateTime FechaAlerta { get; set; }


        [Column("leida")]
        public bool Leida { get; set; }



        [ForeignKey(nameof(IdUsuario))]
        public Usuario? Usuario { get; set; }



        [ForeignKey(nameof(IdCamion))]
        public Camion? Camion { get; set; }

    }
}