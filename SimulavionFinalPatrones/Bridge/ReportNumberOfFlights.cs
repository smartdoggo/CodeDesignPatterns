using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class ReportNumberOfFlights: AbstractionReports
    {
        public ReportNumberOfFlights(IImplementor implementor) : base(implementor)
        {
        }


        public void GenerateReport()
        {
            Console.WriteLine("Generando reporte de numero de vuelos");
            implementor.GenerateReport("NumberOfFlights");
        }
    }
}
