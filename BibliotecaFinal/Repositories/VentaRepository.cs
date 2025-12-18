using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFinal.Models;
using BibliotecaFinal.AplicationDbContext;

namespace BibliotecaFinal.Repositories
{
    public class VentaRepository
    {
        public static void RegistrarVenta(Venta venta)
        {
            using (var context = new AplicationDbContext.AplicationDbContext())
            {
                context.Ventas.Add(venta);
                context.SaveChanges();
            }
        }
        public List<Venta> ObtenerVentas()
        {
            using (var context = new AplicationDbContext.AplicationDbContext())
            {
                return context.Ventas.ToList();
            }
        }
        

       
    }
}
