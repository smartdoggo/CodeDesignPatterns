using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class AbstractionReports
    {
        protected IImplementor implementor;
        public AbstractionReports(IImplementor implementor)
        {
            this.implementor = implementor;
        }
        public void GenerateReport()
        {
            implementor.GenerateReport("");
        }
    }
}
