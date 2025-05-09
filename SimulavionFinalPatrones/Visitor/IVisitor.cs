using SimulavionFinalPatrones.Abstract_Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Visitor
{
    public interface IVisitor
    {
        
        void visit(ICommercialPlane a);
        void visit(IPrivatePlane b);

        void visit(IHelicopter c);

        void visit(ISurveillanceDrone d);
    }
}
