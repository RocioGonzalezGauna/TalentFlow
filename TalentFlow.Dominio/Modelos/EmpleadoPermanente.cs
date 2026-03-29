using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentFlow.Dominio.Modelos
{
    public class EmpleadoPermanente : Empleado
    {
        public override decimal CalcularBonificacion()
        {
            if (Antiguedad > 5)
                return Sueldo * 0.10m;

            return 0;
        }

        public override string ObtenerIdentificador()
        {
            return $"[PERMANENTE] {Nombre} {Apellido}";
        }
    }
}
