using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimulavionFinalPatrones.Abstract_Factory
{
    public interface AbstractFactorySimulacion
    {
        void crearSimulacion();

        void requestDetails();
        CommercialPlane getCommercialPlane();
        PrivatePlane getPrivatePlane();
        Helicopter getHelicopter();
        SurveillanceDrone getSurveillanceDrone();
    }
}
