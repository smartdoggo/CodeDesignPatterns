using SimulavionFinalPatrones.Abstract_Factory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Visitor
{
    public class VisitorNumberOfFlights: IVisitor
    {

        public void visit(ICommercialPlane a)
        {
            Console.WriteLine("Visitando avion comercial");
            int cantidad = a.cantidadVuelos;
            Console.WriteLine("Cantidad de vuelos: " + cantidad);


        }
        public void visit(IPrivatePlane b)
        {
            Console.WriteLine("Visitando avion privado");
            int cantidad = b.cantidadVuelos;
            Console.WriteLine("Cantidad de vuelos: " + cantidad);

        }
        public void visit(IHelicopter c)
        {
            Console.WriteLine("Visitando helicoptero");
            int cantidad = c.cantidadVuelos;
            Console.WriteLine("Cantidad de vuelos: " + cantidad);

        }
        public void visit(ISurveillanceDrone d)
        {
            Console.WriteLine("Visitando drone de vigilancia");
            int cantidad = d.cantidadVuelos;
            Console.WriteLine("Cantidad de vuelos: " + cantidad);

        }
    }
}
