using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace VerificaViggi1
{
    internal class Program
    {
       public interface IDispositivo
        {
            public string EseguiDiagnostica();
        }

        public class BatteriaEventArgs : EventArgs
        {
            private int _batteria;
            private string _modello;
            public int batteria { get { return _batteria; } }
            public string modello { get { return _modello; } }

            public BatteriaEventArgs(int p, string m)
            {
                _batteria = p;
                _modello = m;
            }
        }
        public class CSmartphone : IDispositivo, IComparable
        {
            private string _marca;
            private int _batteria;

            public string marca
            {
                get { return _marca; }
                set { if (value.Length <= 0 || value.Length > 8) throw new ArgumentException("Errore"); _marca = value; }
            }
            public int batteria
            {
                get { return _batteria; }
                set { if (value < 0 || value > 100) throw new ArgumentException("Errore"); _batteria = value; }
            }

            public CSmartphone()
            {
                marca = "marca";
                batteria = 0;
            }

            public CSmartphone(string s, int b)
            {
                marca = s;
                batteria = b;
            }

            public int CompareTo(object? obj)
            {
                CSmartphone temp = (CSmartphone)obj;
                return this._batteria.CompareTo(temp.batteria);
            }

            public EventHandler<BatteriaEventArgs>? BatteriaScarica;

            protected void OnBatteriaScarica(BatteriaEventArgs e)
            {
                BatteriaScarica?.Invoke(this, e);
            }

            public string EseguiDiagnostica()
            {
                if (_batteria < 20)
                {
                    OnBatteriaScarica(new BatteriaEventArgs(_batteria, _marca));
                }
                return "Batteria: " + _batteria;
            }
        }

        static void Main(string[] args)
        {
            static void GestisciBatteria(object? sender, BatteriaEventArgs e)
            {
                Console.WriteLine("Allarme, Batteria quasi scarsi: " + e.batteria + " dello Smartphone: " + e.modello);
            }

            CSmartphone s1 = new CSmartphone();
            CSmartphone s2 = new CSmartphone("Test", 100);

            s1.BatteriaScarica += GestisciBatteria;
            s2.BatteriaScarica += GestisciBatteria;

            IDispositivo[] array = [s1, s2];

            for(int i = 0; i < 2; i++)
            {
                Console.WriteLine(array[i].EseguiDiagnostica());
            }
        }
    }
}
