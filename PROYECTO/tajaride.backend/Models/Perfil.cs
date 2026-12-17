using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TajaRide.Api.Models;

[Flags]
public enum Visible { Foto = 1, Localidad = 2, Preferencias = 4, Descripcion = 8 }

[Flags]
public enum Categoria
{
    Solicitudes = 1, Respuestas = 2, Cancelaciones = 4, Recogidas = 8, Espera = 32,
    Todas = Solicitudes | Respuestas | Cancelaciones | Recogidas | Espera
}

public class Persona
{
    public int IdUsuario { get; init; }
    public string? Nombre { get; init; }
    public string? Apellidos { get; init; }
    public string? Imagen { get; init; }
}

[Table("PERFILESTAJARIDE")]
public class Perfil
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int IdUsuario { get; set; }
    [MaxLength(80)] public string? Localidad { get; set; }
    [MaxLength(300)] public string? Descripcion { get; set; }
    [Column(TypeName = "varchar(max)")] public string? Foto { get; set; }
    public int Preferencias { get; set; }
    public Categoria Avisos { get; set; } = Categoria.Todas;
    public Visible Visibilidad { get; set; } = Visible.Foto;
}
