using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace VerificaViggi1
{
    internal class Program
    {
        public class Telefono
        {
            private int _batteria;
            public int batteria
            {
                get { return _batteria; }
                set { _batteria = value; }
            }

            public Telefono()
            {
                _batteria = 100;
            }

            public Telefono(int n)
            {
                if(n < 0 || n > 100)
                {
                    throw new ArgumentException("Errore");
                }
                _batteria = n;
            }

            public event Action<Telefono, int>? BatteriaScarica;

            public string ControllaBatteria()
            {
                if (_batteria < 20)
                {
                    BatteriaScarica?.Invoke(this, _batteria);
                    return "Attenzione, la batteria del telefono è al " + _batteria + "%";
                }
                return "La batteria del telefono è al " + _batteria + "%";
            }
        }

        static void Main(string[] args)
        {
            static void AllarmeBatteria(Telefono tel, int percentuale)
            {
                Console.WriteLine("La batteria del telefono è al " + tel.batteria);
            }

            Telefono tel1 = new Telefono(12);
            tel1.BatteriaScarica += AllarmeBatteria;

            Console.WriteLine(tel1.ControllaBatteria());
        }
    }
}
