using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Composite
{
    internal abstract class ComponentRuta
    {
        public string nombre { get; set; }
        public double precio { get; set; }

        public ComponentRuta(string nombre, double precio)
        {
            this.nombre = nombre;
            this.precio = precio;
        }
    }
}
