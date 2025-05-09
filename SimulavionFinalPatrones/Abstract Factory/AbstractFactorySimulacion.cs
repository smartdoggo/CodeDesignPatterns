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

        ICommercialPlane getCommercialPlane();
        IPrivatePlane getPrivatePlane();
        IHelicopter getHelicopter();
        ISurveillanceDrone getSurveillanceDrone();
    }
}
