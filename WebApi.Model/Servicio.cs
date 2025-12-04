using System.Collections.Generic;

namespace ReservasCitas.Models
{
    public class Servicio
    {
        public int IdServicio { get; set; }
        public int IdProveedor { get; set; }
        public string Nombre { get; set; }
        public int DuracionMin { get; set; }
        public decimal Precio { get; set; }

    }
}
