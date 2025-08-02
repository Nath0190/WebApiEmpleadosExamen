namespace WebApiEmpleados.Models
{
    public class Empleado
    {
        public int Empleado_Id {get; set;}
        public int Puesto_Id { get; set; }
        public string Nombre { get; set; }
        public string APaterno { get; set; }
        public string AMaterno { get; set; } 
        public string NombrePuesto { get; set; }
    }
}
