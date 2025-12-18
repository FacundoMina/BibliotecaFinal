namespace BibliotecaFinal.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string TipoVehiculo { get; set; }
        public bool disponible { get; set; }

        public Vehiculo(int id, string marca, string modelo, string tipoVehiculo){}


    }
}
