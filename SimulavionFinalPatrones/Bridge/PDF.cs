using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PDF : IImplementor
    {
        public override void GenerateReport(string abs)
        {
            Console.WriteLine("Generando reporte en PDF");
            if (abs == "TotalCost")
            {
                Console.WriteLine("Reporte de costo total en PDF");
            }
            else if (abs == "NumberOfFlights")
            {
                Console.WriteLine("Reporte de numero de vuelos en PDF");
            }
            else
            {
                Console.WriteLine("Tipo de reporte no valido");
            }
        }
   
    }
}
