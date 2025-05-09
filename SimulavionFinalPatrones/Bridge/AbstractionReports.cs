using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public abstract class AbstractionReports
    {
        protected IImplementor implementor;
        public AbstractionReports(IImplementor implementor)
        {
            this.implementor = implementor;
        }
        public abstract void GenerateReport();
       
    }
}
