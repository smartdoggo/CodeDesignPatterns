using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public class SimulacionMilitar : AbstractFactorySimulacion
    {
        public CommercialPlane fighterJet { get; set; }
        public PrivatePlane bomber { get; set; }
        public Helicopter helicopter { get; set; }
        public SurveillanceDrone surveillanceDrone { get; set; }
        public void crearSimulacion()
        {
            fighterJet = new CommercialPlane("Lockheed Martin", "F-22 Raptor");
            bomber = new PrivatePlane("Northrop Grumman", "B-2 Spirit");
            helicopter = new Helicopter("Boeing", "AH-64 Apache");
            surveillanceDrone = new SurveillanceDrone("General Atomics", "MQ-9 Reaper");
        }

        public void requestDetails()
        {
            Console.WriteLine("Detalles de la simulacion militar:");
            fighterJet.requestDetails();
            bomber.requestDetails();
            helicopter.requestDetails();
            surveillanceDrone.requestDetails();
        }

        public CommercialPlane getCommercialPlane()
        {
            return fighterJet;
        }
        public PrivatePlane getPrivatePlane()
        {
            return bomber;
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
