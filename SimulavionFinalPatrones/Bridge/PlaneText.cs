using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Bridge
{
    public class PlaneText : AbstractionReports
    {
        public PlaneText(IImplementor implementor) : base(implementor)
        {
        }
   
    }
}
