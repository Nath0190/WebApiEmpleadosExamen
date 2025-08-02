namespace WebApiEmpleados.Models
{
    public class Salario
    {
        public int Salario_Id { get; set; }
        public int Puesto_Id { get; set; } 
        public decimal MontoDiario { get; set; }
        public decimal SalarioMensual { get; set; }

    }
}
