using System;
using BibliotecaFinal.Models;
using BibliotecaFinal.Repositories;
using BibliotecaFinal;
using BibliotecaFinal.AplicationDbContext;
do 
{
    Console.WriteLine("================================================");
    Console.WriteLine("\tMenu Principal");
    Console.WriteLine("================================================");
    Console.WriteLine();
    Console.WriteLine("1.Registrar un nuevo vehiculo");
    Console.WriteLine("2.Registrar cliente");
    Console.WriteLine("3.Registrar venta");
    Console.WriteLine("4.Reporte de ventas ");
    Console.WriteLine("5.Reportes de venta por tipo de vehiculo");
    Console.WriteLine("6.Salir");
    Console.WriteLine();
    Console.Write("Seleccione una opcion: ");
    string opcion = Console.ReadLine();
    Console.Clear();

    if (opcion == "1")
    {
        Console.WriteLine("Ingrese Id del vehiculo");
        int Id = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la marca del vehiculo");
        string Marca = Console.ReadLine();
        Console.WriteLine("Ingrese el modelo");
        string Modelo = Console.ReadLine();
        Console.WriteLine("Ingrese el tipo de vehiculo");
        string TipoVehiculo = Console.ReadLine();
        if (TipoVehiculo == "sedan" || TipoVehiculo == "SUV" || TipoVehiculo == "pickup" || TipoVehiculo == "hatchback")
        {
            Console.WriteLine("Marca perteneciente a la consecionaria");
        }
        else
        {
            Console.WriteLine("Tipo de vehiculo no reconocido, intente nuevamente");
            continue;
        }
        Vehiculo vehiculo = new(Id, Marca, Modelo, TipoVehiculo)
        {
            disponible = true
        };
        VehiculoRepository.RegistrarVehiculo(vehiculo);
    }
    if (opcion == "2")
    {
        Console.WriteLine("Ingrese el nombre del cliente");
        string NombreCliente = Console.ReadLine();
        Console.WriteLine("Ingrese el Documento del cliente");
        int DocumentoCliente = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el correo del cliente");
        string CorreoCliente = Console.ReadLine();
       
        Cliente cliente = new Cliente
        {
            Nombre = NombreCliente,
            Documento = DocumentoCliente,
            Correo = CorreoCliente
        };
        ClienteRepository.RegistrarCliente(cliente);
    }
    if (opcion == "3")
    {
        Console.WriteLine("Ingrese Nombre del cliente:");
        string NombreClienteVenta = Console.ReadLine();
        Console.WriteLine("Ingrese tipo de vehiculo vendido:");
        int TipoVehiculoVendido = int.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese la fecha de la venta (YYYY-MM-DD):");
        DateTime fechaVenta = DateTime.Parse(Console.ReadLine());
        Console.WriteLine("Ingrese el precio de la venta:");
        decimal precioVenta = decimal.Parse(Console.ReadLine());
        Venta venta = new Venta
        {
            Fecha = fechaVenta,
            Precio = precioVenta
        };
        VentaRepository.RegistrarVenta(venta);
    }
    if (opcion == "4")
    {
        Console.WriteLine("Ingrese fecha de venta a consultar (YYYY-MM-DD):");
        DateTime fechaConsulta = DateTime.Parse(Console.ReadLine());
        VentaRepository ventaRepository = new VentaRepository();
       foreach (var venta in ventaRepository.ObtenerVentas())
    
        if (venta.Fecha.Date == fechaConsulta.Date)
        {
            Console.WriteLine($"ID Venta: {venta.Id},Nombre del Cliente {venta.NombreClienteVenta}, Fecha: {venta.Fecha.ToShortDateString()}, Vehiculo: {venta.TipoVehiculoVendido} Precio: {venta.Precio}");
         }


        
    }
    if (opcion == "5")
    {
        Console.WriteLine("Ingrese el tipo de Vehiculo que quiere saber");
        string TipoVehiculoConsulta = Console.ReadLine();
       

    }
    if (opcion == "6")
    {
        break;
    }
  
} while(true);