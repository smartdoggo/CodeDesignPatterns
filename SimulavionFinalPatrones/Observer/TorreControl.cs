using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SimulavionFinalPatrones.Abstract_Factory;

namespace SimulavionFinalPatrones.Observer
{
    public class TorreControl
    {
        private string _codigoAlerta;
        public List<Aircraft> _observadores = new List<Aircraft>();


        public void Suscribir(Aircraft aeronave)
        {
            if (!_observadores.Contains(aeronave))
            {
                _observadores.Add(aeronave);
            }
        }

        public void Desuscribir(Aircraft aeronave)
        {
            if (_observadores.Contains(aeronave))
            {
                _observadores.Remove(aeronave);
            }
        }

        public void NotificarAlerta(string codigo)
        {
            Console.WriteLine($"Notificando alerta {codigo} a aeronaves relevantes...");

            if (!_alertasPorTipo.ContainsKey(codigo))
            {
                Console.WriteLine("Código de alerta no reconocido.");
                return;
            }

            var tiposPermitidos = _alertasPorTipo[codigo];

            foreach (var aeronave in _observadores)
            {
                if (tiposPermitidos.Contains(aeronave.GetType()))
                {
                    aeronave.Update(codigo);
                }
            }
        }


        public string GetCodigoAlerta()
        {
            return _codigoAlerta;
        }

        private Dictionary<string, List<Type>> _alertasPorTipo = new Dictionary<string, List<Type>>
        {
                { "A1", new List<Type> { typeof(CommercialPlaneCivil), typeof(CommercialPlaneMilitar) } }, // emergencia médica
                { "B3", new List<Type> { typeof(IHelicopter) } }, // cierre de pista
                { "M5", new List<Type> { typeof(ISurveillanceDrone) } }, // cruce no autorizado
        };


    }
}
