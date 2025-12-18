using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFinal.Models;
using BibliotecaFinal.AplicationDbContext;

namespace BibliotecaFinal.Repositories
{
    public class VehiculoRepository
    {
        public static void RegistrarVehiculo(Vehiculo vehiculo)
        {
            using (var context = new AplicationDbContext.AplicationDbContext())
            {
                context.Vehiculos.Add(vehiculo);
                context.SaveChanges();
            }
        }

    }
}
