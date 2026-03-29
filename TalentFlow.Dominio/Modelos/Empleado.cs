using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TalentFlow.Dominio.Modelos
{
    public abstract class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Telefono { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal Sueldo { get; set; }
        public string Cargo { get; set; }
        public string Area { get; set; }
        public bool Activo { get; set; }
        public string Ciudad { get; set; }
        public string Provincia { get; set; }
        public string Nacionalidad { get; set; }
        public string Genero { get; set; }

        // Propiedad calculada de antigüedad en años
        public int Antiguedad => (int)((DateTime.Now - FechaIngreso).TotalDays / 365);

        // Método abstracto: cada clase derivada implementará su bonificación
        public abstract decimal CalcularBonificacion();

        // Método virtual: devuelve nombre + apellido
        public virtual string ObtenerIdentificador()
        {
            return $"{Nombre} {Apellido}";
        }

        // Método virtual: elegible para anticipo si tiene más de 1 año de antigüedad
        public virtual bool EsElegibleParaAnticipo()
        {
            return Antiguedad > 1;
        }
    }
}
