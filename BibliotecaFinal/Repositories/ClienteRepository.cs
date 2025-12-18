using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaFinal.Models;
using BibliotecaFinal.AplicationDbContext;

namespace BibliotecaFinal.Repositories
{
    public class ClienteRepository
    {
        public static void RegistrarCliente(Cliente cliente)
        {
            using (var context = new AplicationDbContext.AplicationDbContext())
            {
                context.Clientes.Add(cliente);
                context.SaveChanges();
            }
        }   
    }
}
