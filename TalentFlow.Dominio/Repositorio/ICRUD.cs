using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentFlow.Dominio.Modelos;

namespace TalentFlow.Dominio.Repositorios
{
    public interface ICRUD
    {
        void Agregar(Empleado empleado);
        void Eliminar(int id);
        void Actualizar(Empleado empleado);
        List<Empleado> ObtenerTodos();
    }
}