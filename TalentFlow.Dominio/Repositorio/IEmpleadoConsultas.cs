using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentFlow.Dominio.Modelos;

namespace TalentFlow.Dominio.Repositorios
{
    public interface IEmpleadoConsultas
    {
        // LINQ
        List<Empleado> ObtenerActivos();
        List<Empleado> ObtenerConAntiguedadMayorA(int anios);
        List<string> ObtenerCargosUnicos();
        decimal ObtenerPromedioSueldosPorProvincia(string provincia);

        // Lambda
        List<Empleado> BuscarPorNombre(string texto);
        List<Empleado> FiltrarPorCargo(string texto);
        List<Empleado> OrdenarPorFechaNacimientoDesc();
        bool ExisteEmpleadoConEmail(string email);
    }
}
