using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Abstract_Factory;

namespace SimulavionFinalPatrones.Observer
{
    internal class TorreControl
    {

        public List<Aircraft> _observadores = new List<Aircraft>();

        public void Suscribir(Aircraft aeronave)
        {
            _observadores.Add(aeronave);
        }

        public void Desuscribir(Aircraft aeronave)
        {
            _observadores.Remove(aeronave);
        }

        public void NotificarAlerta(string codigo)
        {
            foreach (var aeronave in _observadores)
            {
                aeronave.Update(codigo);
            }
        }

    }
}
