using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public class SimulacionCivil : AbstractFactorySimulacion
    {
        public CommercialPlane commercialPlane { get; set; }
        public PrivatePlane privatePlane { get; set; }
        public Helicopter helicopter { get; set; }
        public SurveillanceDrone surveillanceDrone { get; set; }
        public void crearSimulacion()
        {
            commercialPlane = new CommercialPlane("Boeing", "737");
            privatePlane = new PrivatePlane("Cessna", "Citation");
            helicopter = new Helicopter("Bell", "407");
            surveillanceDrone = new SurveillanceDrone("DJI", "Mavic");
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles de la simulacion civil:");
            commercialPlane.requestDetails();
            privatePlane.requestDetails();
            helicopter.requestDetails();
            surveillanceDrone.requestDetails();
        }
        public CommercialPlane getCommercialPlane()
        {
            return commercialPlane;
        }
        public PrivatePlane getPrivatePlane()
        {
            return privatePlane;
        }
        public Helicopter getHelicopter()
        {
            return helicopter;
        }
        public SurveillanceDrone getSurveillanceDrone()
        {
            return surveillanceDrone;
        }
    }
}
