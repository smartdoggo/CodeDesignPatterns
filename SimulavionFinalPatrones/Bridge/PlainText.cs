using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PlainText : IImplementor
    {

        public override void GenerateReport(string abs)
        {
            Console.WriteLine("Generando reporte en texto plano");
            if (abs == "TotalCost")
            {
                Console.WriteLine("Reporte de costo total en texto plano");
            }
            else if (abs == "NumberOfFlights")
            {
                Console.WriteLine("Reporte de numero de vuelos en texto plano");
            }
            else
            {
                Console.WriteLine("Tipo de reporte no valido");
            }
        }

    }
}
