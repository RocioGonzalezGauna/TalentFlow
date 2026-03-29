using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentFlow.Dominio.Modelos
{
    public class EmpleadoTemporal : Empleado
    {
        public override decimal CalcularBonificacion()
        {
            // Bonificación 5% si tiene más de 2 años
            if (Antiguedad > 2)
                return Sueldo * 0.05m;
            return 0;
        }

        public override bool EsElegibleParaAnticipo()
        {
            // Temporal nunca es elegible
            return false;
        }

        public override string ObtenerIdentificador()
        {
            return $"[Temporal] {Nombre} {Apellido}";
        }
    }
}