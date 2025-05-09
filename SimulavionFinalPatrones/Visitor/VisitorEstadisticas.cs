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
        public void visit(ICommercialPlane a)
        {
            Console.WriteLine("Visitando avion comercial");
        }
        public void visit(IPrivatePlane b)
        {
            Console.WriteLine("Visitando avion privado");
        }
        public void visit(IHelicopter c)
        {
            Console.WriteLine("Visitando helicoptero");
        }
        public void visit(ISurveillanceDrone d)
        {
            Console.WriteLine("Visitando drone de vigilancia");
        }
    
    
    }
}
