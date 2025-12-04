using System;

namespace ReservasCitas.Models
{
    public class Cita
    {
        public int IdCita { get; set; }
        public int IdUsuario { get; set; }
        public int IdServicio { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = "pendiente"; 
        
    }
}
