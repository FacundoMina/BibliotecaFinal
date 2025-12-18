using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaFinal.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }

        public string NombreClienteVenta { get; set; }

        public string TipoVehiculoVendido { get; set; }



        public decimal Precio { get; set; }
        public Venta() { }
    }
}
