using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace VerificaViggi1
{
    internal class Program
    {
        public class TemperaturaEventArgs : EventArgs
        {
            private int _temperatura;
            public int temperatura
            {
                get { return _temperatura; }
            }

            public TemperaturaEventArgs(int t)
            {
                _temperatura = t;
            }
        }

        public class Computer
        {
            private int _temperatura;
            public int temperatura
            {
                get { return _temperatura; }
                set { if (value < -273) throw new ArgumentException("Errore"); _temperatura = value; }
            }

            public Computer()
            {
                _temperatura = 0;
            }
            public Computer(int t)
            {
                _temperatura = t;
            }

            public event EventHandler<TemperaturaEventArgs>? TemperaturaElevata;

            protected virtual void OnTemperaturaElevata(TemperaturaEventArgs e)
            {
                TemperaturaElevata?.Invoke(this, e);
            }

            public void ControllaTemperatura(int temperatura)
            {
                _temperatura = temperatura;

                if (temperatura > 75)
                {
                    OnTemperaturaElevata(new TemperaturaEventArgs(_temperatura));
                }
            }
        }

        static void Main(string[] args)
        {
            static void GestisciTemperatura(object? sender, TemperaturaEventArgs e)
            {
                Console.WriteLine("Allarme, temperatura: " + e.temperatura + " > 75");
            }

            Computer[] array = [new Computer(65), new Computer(85)];

            for(int i = 0; i < array.Length; i++)
            {
                array[i].TemperaturaElevata += GestisciTemperatura;
                array[i].ControllaTemperatura(array[i].temperatura);
            }
        }
    }
}
