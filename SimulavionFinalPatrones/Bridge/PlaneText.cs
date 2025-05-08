using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PlaneText : IImplementor
    {

        public override void GenerateReport()
        {
            Console.WriteLine("Generando reporte en texto plano");
        }

    }
}
