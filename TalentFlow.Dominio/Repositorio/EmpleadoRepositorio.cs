using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TalentFlow.Dominio.Modelos;


namespace TalentFlow.Dominio.Repositorios
{
    public class EmpleadoRepositorio : ICRUD, IEmpleadoConsultas
    {
        private List<Empleado> empleados;

        // Evento
        public delegate void EmpleadoAgregadoHandler(Empleado empleado);
        public event EmpleadoAgregadoHandler EmpleadoAgregado;

        public EmpleadoRepositorio()
        {
            empleados = GenerarDatosSimulados();
        }

        private List<Empleado> GenerarDatosSimulados()
        {
            return new List<Empleado>
            {
                new EmpleadoPermanente
                {
                    Id = 1,
                    Nombre = "Ana",
                    Apellido = "Gomez",
                    Email = "ana@gmail.com",
                    FechaIngreso = DateTime.Now.AddYears(-6),
                    Sueldo = 2000000,
                    Cargo = "Developer",
                    Provincia = "Buenos Aires",
                    Activo = true,
                    FechaNacimiento = new DateTime(1990, 5, 10)
                },
                new EmpleadoTemporal
                {
                    Id = 2,
                    Nombre = "Luis",
                    Apellido = "Perez",
                    Email = "luis@gmail.com",
                    FechaIngreso = DateTime.Now.AddMonths(-6),
                    Sueldo = 1900000,
                    Cargo = "Tester",
                    Provincia = "Cordoba",
                    Activo = true,
                    FechaNacimiento = new DateTime(1995, 8, 20)
                },
                new EmpleadoPermanente
                {
                    Id = 3,
                    Nombre = "Carla",
                    Apellido = "Lopez",
                    Email = "carla@gmail.com",
                    FechaIngreso = DateTime.Now.AddYears(-3),
                    Sueldo = 3000000,
                    Cargo = "Analista",
                    Provincia = "Buenos Aires",
                    Activo = false,
                    FechaNacimiento = new DateTime(1988, 2, 15)
                },
                new EmpleadoTemporal
                {
                    Id = 4,
                    Nombre = "Jorge",
                    Apellido = "Martinez",
                    Email = "jorge@gmail.com",
                    FechaIngreso = DateTime.Now.AddMonths(-18),
                    Sueldo = 1500000,
                    Cargo = "Soporte",
                    Provincia = "Cordoba",
                    Activo = true,
                    FechaNacimiento = new DateTime(1992, 11, 5)
                },
                new EmpleadoPermanente
                {
                    Id = 5,
                    Nombre = "Sofia",
                    Apellido = "Fernandez",
                    Email = "sofia@gmail.com",
                    FechaIngreso = DateTime.Now.AddYears(-7),
                    Sueldo = 1980000,
                    Cargo = "Project Manager",
                    Provincia = "Buenos Aires",
                    Activo = true,
                    FechaNacimiento = new DateTime(1985, 9, 30)
                }
            };
        }

        // CRUD
        public void Agregar(Empleado empleado)
        {
            empleados.Add(empleado);
            EmpleadoAgregado?.Invoke(empleado);
        }

        public void Eliminar(int id)
        {
            var emp = empleados.FirstOrDefault(e => e.Id == id);
            if (emp != null) empleados.Remove(emp);
        }

        public void Actualizar(Empleado empleado)
        {
            var emp = empleados.FirstOrDefault(e => e.Id == empleado.Id);
            if (emp != null)
            {
                empleados.Remove(emp);
                empleados.Add(empleado);
            }
        }

        public List<Empleado> ObtenerTodos()
        {
            return empleados;
        }

        // Consultas LINQ
        public List<Empleado> ObtenerActivos()
        {
            var query = from e in empleados
                        where e.Activo
                        select e;
            return query.ToList();
        }

        public List<Empleado> ObtenerConAntiguedadMayorA(int anios)
        {
            var query = from e in empleados
                        where e.Antiguedad > anios
                        select e;
            return query.ToList();
        }

        public List<string> ObtenerCargosUnicos()
        {
            var query = (from e in empleados
                         select e.Cargo).Distinct();
            return query.ToList();
        }

        public decimal ObtenerPromedioSueldosPorProvincia(string provincia)
        {
            var query = from e in empleados
                        where e.Provincia == provincia
                        select e.Sueldo;
            return query.Any() ? query.Average() : 0;
        }

        // Consultas Lambda
        public List<Empleado> BuscarPorNombre(string texto)
        {
            return empleados.Where(e => e.Nombre.ToLower().Contains(texto.ToLower())).ToList();
        }

        public List<Empleado> FiltrarPorCargo(string texto)
        {
            return empleados
                .Where(e => e.Cargo != null && e.Cargo.ToLower().Contains(texto.ToLower()))
                .ToList();
        }

        public List<Empleado> OrdenarPorFechaNacimientoDesc()
        {
            return empleados.OrderByDescending(e => e.FechaNacimiento).ToList();
        }

        public bool ExisteEmpleadoConEmail(string email)
        {
            return empleados.Any(e => e.Email == email);
        }
    }
}
