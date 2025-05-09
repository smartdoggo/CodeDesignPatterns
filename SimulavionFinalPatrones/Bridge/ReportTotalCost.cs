using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class ReportTotalCost : AbstractionReports
    {
        public ReportTotalCost(IImplementor implementor) : base(implementor)
        {
        }

        public override void GenerateReport()
        {
            Console.WriteLine("Generando reporte de costo total");
            implementor.GenerateReport("2");
        }

    }
}
