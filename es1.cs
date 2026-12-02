using System.Diagnostics;

namespace VerificaViggi1
{
    internal class Program
    {
        public interface IDispositivoDiRete
        {
            public string EseguiTest();
        }

        public class CServer : IDispositivoDiRete, IComparable
        {
            private string _nome;
            private int _priorita;

            public string nome
            {
                get { return _nome; }
                set { _nome = value; }
            }
            public int priorita
            {
                get { return _priorita; }
                set { _priorita = value; }
            }

            public CServer()
            {
                _nome = "server";
                _priorita = 1;
            }

            public CServer(string n, int p)
            {
                if (n.Length <= 0 || p < 0)
                {
                    throw new ArgumentException("Errore");
                }
                _nome = n;
                _priorita = p;
            }
            public string EseguiTest()
            {
                Random random = new Random();

                int temperatura = random.Next(20, 101);
                int soglia = 70;

                if (temperatura > soglia)
                {
                    int superamento = temperatura - soglia;

                    AllarmeTemperatura?.Invoke(this, superamento);

                    return $"Test diagnostico eseguito su Server: {_nome} NON Passato";
                }
                return $"Test diagnostico eseguito su Server: {_nome} Passato";
            }

            public int CompareTo(object? obj)
            {
                CServer server = (CServer)obj;

                return _priorita.CompareTo(server.priorita);
            }

            public event Action<CServer, int>? AllarmeTemperatura;
        }

        public class CSwitch : IDispositivoDiRete
        {
            private string _modello;
            public string modello
            {
                get { return _modello; }
                set { _modello = value; }
            }

            public CSwitch()
            {
                _modello = "Switch";
            }
            public CSwitch(string m)
            {
                if (m.Length <= 0)
                {
                    throw new ArgumentException("Errore");
                }
                _modello = m;
            }

            public string EseguiTest()
            {
                return "Test diagnostico eseguito su Switch: " + _modello + " passato";
            }
        }

        static void Main(string[] args)
        {
            static void GestisciAllarme(CServer server, int superamento)
            {
                Console.WriteLine("Allarme attivato sul server: " + server.nome);
            }

            CServer server1 = new CServer();
            CServer server2 = new CServer("ServerB", 15);

            server1.AllarmeTemperatura += GestisciAllarme;
            server2.AllarmeTemperatura += GestisciAllarme;

            CSwitch switch1 = new CSwitch();
            CSwitch switch2 = new CSwitch("ciao");

            IDispositivoDiRete[] dispositivi = new IDispositivoDiRete[4];

            dispositivi[0] = server1;
            dispositivi[1] = server2;
            dispositivi[2] = switch1;
            dispositivi[3] = switch2;

            for(int i = 0; i < dispositivi.Length; i++)
            {
                Console.WriteLine(dispositivi[i].EseguiTest());
            }
        }
        
    }
}
