using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace VerificaViggi1
{
    internal class Program
    {
        public interface IDispositivoDiRete
        {
            public string EseguiTest();
        }

        public class CSwitch : IDispositivoDiRete
        {
            private string _modello;
            public string modello
            {
                get { return _modello; }
                set { if (value.Length <= 0) throw new ArgumentException("Errore"); _modello = value; }
            }

            public CSwitch()
            {
                modello = "switch";
            }
            public CSwitch(string n)
            {
                modello = n;
            }

            public string EseguiTest()
            {
                return "Test diagnostico eseguito su Switch: " + _modello + " Passato";
            }
        }

        public class TemperaturaEventArgs : EventArgs
        {
            private int _temperatura;
            public int priorita { get { return _temperatura; } }

            public TemperaturaEventArgs(int p)
            {
                _temperatura = p;
            }
        }

        public class CServer : IDispositivoDiRete, IComparable
        {
            private string _nome;
            private int _priorita;
            public string nome
            {
                get { return _nome; }
                set { if (value.Length <= 0) throw new ArgumentException("Errore"); _nome = value; }
            }
            public int priorita
            {
                get { return _priorita; }
                set { if (value < 0) throw new ArgumentException("Errore"); _priorita = value; }
            }

            public CServer()
            {
                nome = "Server";
                priorita = 0;
            }
            public CServer(string s, int n)
            {
                nome = s;
                priorita = n;
            }

            public int CompareTo(object? obj)
            {
                CServer server = (CServer)obj;
                return this._priorita.CompareTo(server.priorita);
            }

            public event EventHandler<TemperaturaEventArgs>? AllarmeTemperatura;

            protected virtual void OnTemperaturaAumentato(TemperaturaEventArgs e)
            {
                AllarmeTemperatura?.Invoke(this, e);
            }

            public string EseguiTest()
            {
                int random = Random.Shared.Next(101);
                int soglia = Random.Shared.Next(101);

                if (random > soglia)
                {
                    int temp = random - soglia;
                    OnTemperaturaAumentato(new TemperaturaEventArgs(random));
                    return "Soglia superata di " + temp;
                }
                return "Soglia non superata, temperatura: " + random;
            }
        }

        static void Main(string[] args)
        {
            static void GestisciTemperatura(object? sender, TemperaturaEventArgs e)
            {
                Console.WriteLine("Allarme, temperatura superiore alla soglia: " + e.priorita);
            }

            int n = 5;

            CServer s1 = new CServer();
            CServer s2 = new CServer();
            CServer s3 = new CServer();

            s1.AllarmeTemperatura += GestisciTemperatura;
            s2.AllarmeTemperatura += GestisciTemperatura;
            s3.AllarmeTemperatura += GestisciTemperatura;

            IDispositivoDiRete[] array = [s1, s2, s3, new CSwitch(), new CSwitch()];

            for(int i = 0; i < n; i++)
            {
                Console.WriteLine(array[i].EseguiTest());
            }
        }
    }
}
