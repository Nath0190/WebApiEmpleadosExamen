using WebApiEmpleados.Models;
using System.Data;
using System.Data.SqlClient;


namespace WebApiEmpleados.Data
{
    public class EmpleadoData
    {
        private readonly string connection;
        public EmpleadoData(IConfiguration config)
        {
            connection = config.GetConnectionString("connectionLocal")!;
        }

        public async Task<Empleado> ObtenerEmpleado(int id) 
        {
            Empleado emp = new Empleado();
            using (var conn = new SqlConnection(connection)) { 
                
                await conn.OpenAsync();
                SqlCommand comm = new SqlCommand("sp_ObtenerEmpleado", conn);
                comm.Parameters.AddWithValue("@p_Empleado_id", id);
                comm.CommandType = CommandType.StoredProcedure;

                using (var read = await comm.ExecuteReaderAsync()) 
                {
                    while (await read.ReadAsync())
                    {
                        emp = new Empleado
                        {
                            Empleado_Id = Convert.ToInt32(read["Empleado_Id"]),
                            Nombre = read["Nombre"].ToString(),
                            APaterno = read["APaterno"].ToString(),
                            AMaterno= read["AMaterno"].ToString(),
                            NombrePuesto = read["NombrePuesto"].ToString()
                        };
                    }
                }
            }
            return emp;
        }

        public async Task<bool> CrearEmpleado(Empleado obj)
        {
            bool Resp = true;
            using (var conn = new SqlConnection(connection))
            {
                SqlCommand comm = new SqlCommand("sp_CreaEmpleado", conn);
                comm.Parameters.AddWithValue("@p_Nombre", obj.Nombre);
                comm.Parameters.AddWithValue("@p_APaterno", obj.APaterno);
                comm.Parameters.AddWithValue("@p_AMaterno", obj.AMaterno);
                comm.Parameters.AddWithValue("@p_Puesto_Id ", obj.Puesto_Id);

                comm.CommandType = CommandType.StoredProcedure;

                try
                {
                    await conn.OpenAsync();
                    Resp = await comm.ExecuteNonQueryAsync() > 0 ? true :false;
                }
                catch {
                    Resp = false;
                }
            }
            return Resp;
        }

        public async Task<bool> ActualizarEmpleado(Empleado obj)
        {
            bool Resp = true;
            using (var conn = new SqlConnection(connection))
            {

               
                SqlCommand comm = new SqlCommand("sp_ActualizarEmpleado", conn);
                comm.Parameters.AddWithValue("@p_Empleado_id", obj.Empleado_Id);
                comm.Parameters.AddWithValue("@p_Nombre", obj.Nombre);
                comm.Parameters.AddWithValue("@p_APaterno", obj.APaterno);
                comm.Parameters.AddWithValue("@p_AMaterno", obj.AMaterno);
                comm.Parameters.AddWithValue("@p_Puesto_Id ", obj.Puesto_Id);

                comm.CommandType = CommandType.StoredProcedure;

                try
                {
                    await conn.OpenAsync();
                    Resp = await comm.ExecuteNonQueryAsync() > 0 ? true : false;
                }
                catch
                {
                    Resp = false;
                }
            }
            return Resp;
        }


        public async Task<Salario> ObtenerSueldoEmpleado(int EmpId, int PuestoId )
        {
           Salario salario = new Salario();
            using (var conn = new SqlConnection(connection))
            {

                await conn.OpenAsync();
                SqlCommand comm = new SqlCommand("sp_ObtenerEmpleadoSalario", conn);
                comm.Parameters.AddWithValue("@p_Empleado_Id", EmpId);
                comm.Parameters.AddWithValue("@p_Puesto_Id", PuestoId);

                comm.CommandType = CommandType.StoredProcedure;

                using (var read = await comm.ExecuteReaderAsync())
                {
                    while (await read.ReadAsync())
                    {
                        salario = new Salario
                        {
                            SalarioMensual = Convert.ToDecimal(read["SalarioMensual"])
                        };
                    }
                }
            }
            return salario;
        }
    }
}
