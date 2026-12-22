using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Observer;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public interface Aircraft
    {
        string fabricante { get; set; }
        string modelo { get; set; }
        string placa { get; set; }
        int cantidadVuelos { get; set; }
        void Fly();
        void requestDetails();
        void Update(string codigo);
    }
}
