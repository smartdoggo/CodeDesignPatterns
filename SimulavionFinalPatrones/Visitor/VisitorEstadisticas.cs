using SimulavionFinalPatrones.Abstract_Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Visitor
{
    public class VisitorEstadisticas : IVisitor
    {
        public void visit(CommercialPlane a)
        {
            Console.WriteLine("Visitando avion comercial");
        }
        public void visit(PrivatePlane b)
        {
            Console.WriteLine("Visitando avion privado");
        }
        public void visit(Helicopter c)
        {
            Console.WriteLine("Visitando helicoptero");
        }
        public void visit(SurveillanceDrone d)
        {
            Console.WriteLine("Visitando drone de vigilancia");
        }
    
    
    }
}
