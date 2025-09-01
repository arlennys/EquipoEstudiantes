using System;
using System.Collections.Generic;

namespace Grupo12.Models;

public partial class Equipo
{
  public int id { get; set; }

  public string? nombre { get; set; }

  public string? apellido { get; set; }

  public DateOnly FechaCreacion{ get; set; }

  public int? cantidad_jugadores { get; set; }

  
  public int GrupoId { get; set; }

  public List<Equipo> Equipos { get; set; } = new List<Equipo>();

}

public class Equipos
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public DateTime FechaCreacio { get; set; }
    public int CantidadJugadores { get; set; }
    public string? Equipo { get; set; }
    public int GrupoId { get; set; }
}
public class LoginModel
{
  public string Username { get; set; } = string.Empty;
  public string Password { get; set; } = string.Empty;
}
