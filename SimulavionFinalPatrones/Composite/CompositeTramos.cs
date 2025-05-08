using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Composite
{
    internal class CompositeTramos : ComponentRuta
    {
        List<ComponentRuta> components = new List<ComponentRuta>();
        public CompositeTramos(string nombre) : base(nombre, 0.0)
        {
        }
        public void addTramo(ComponentRuta component)
        {
            components.Add(component);
            Console.WriteLine($"Se agrego el tramo {component.nombre} \n");
        }
        public void removeTramo(ComponentRuta component)
        {
            Console.WriteLine($"Se quito el tramo {component.nombre} \n");
            components.Remove(component);
        }
        public double PrecioTotal
        {
            get
            {
                double total = 0.0;
                foreach(ComponentRuta component in components)
                {
                    if(component.GetType().Name == "CompositeTramos")
                    {
                        total += ((CompositeTramos)component).PrecioTotal;
                    }
                    else
                    {
                        total += component.precio;
                    }
                }
                return total;
            }
        }
    }
}
