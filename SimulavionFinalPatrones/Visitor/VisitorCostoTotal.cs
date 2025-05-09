using SimulavionFinalPatrones.Abstract_Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Visitor
{
    public class VisitorCostoTotal : IVisitor
    {
        public void visit(ICommercialPlane a)
        {
            Console.WriteLine("Visitando avion comercial");
            int cantidad = a.cantidadVuelos;
            double costo = cantidad * 100;
            Console.WriteLine("Costo total: " + costo);

        }
        public void visit(IPrivatePlane b)
        {
            Console.WriteLine("Visitando avion privado");
            int cantidad = b.cantidadVuelos;
            double costo = cantidad * 400;
            Console.WriteLine("Costo total: " + costo);
        }
        public void visit(IHelicopter c)
        {
            Console.WriteLine("Visitando helicoptero");
            int cantidad = c.cantidadVuelos;
            double costo = cantidad * 200;
            Console.WriteLine("Costo total: " + costo);
        }
        public void visit(ISurveillanceDrone d)
        {
            Console.WriteLine("Visitando drone de vigilancia");
            int cantidad = d.cantidadVuelos;
            double costo = cantidad * 150;
            Console.WriteLine("Costo total: " + costo);
        }

    }
}
