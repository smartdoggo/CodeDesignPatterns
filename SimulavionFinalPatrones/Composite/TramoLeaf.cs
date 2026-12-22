using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Composite
{
    internal class TramoLeaf : ComponentRuta
    {
        public TramoLeaf(string nombre, double precio) : base(nombre, precio)
        {
        }
    }
}
