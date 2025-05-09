using SimulavionFinalPatrones.Abstract_Factory;
using SimulavionFinalPatrones.Visitor;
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
            if (abs == "2")
            {
                Console.WriteLine("Reporte de costo total en PDF");
                IVisitor visitor = new VisitorCostoTotal();
                



            }
            else if (abs == "1")
            {
                Console.WriteLine("Reporte de numero de vuelos en PDF");
                IVisitor visitor = new VisitorNumberOfFlights();
                

            }
            else
            {
                Console.WriteLine("Tipo de reporte no valido");
            }
        }
   
    }
}
