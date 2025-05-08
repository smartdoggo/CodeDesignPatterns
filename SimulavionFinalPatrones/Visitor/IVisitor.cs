using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Visitor
{
    internal interface IVisitor
    {
        
        void visit(CommercialPlane a);
        void visit(PrivatePlane b);

        void visit(Helicopter c);

        void visit(SurveillanceDrone d);
    }
}
