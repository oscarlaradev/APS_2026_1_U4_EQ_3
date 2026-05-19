using Clase_ICDIA_Unidad4.Handlers;

namespace Clase_ICDIA_Unidad4.Runners;

public class RunnerAhorcado
{
    public RunnerAhorcado()
    {
        Console.WriteLine("Iniciamos el juego");

        LogicaAhorcado juego = new LogicaAhorcado("gato");

        while (!juego.IsFinished())
        {
            juego.MostrarEstado();

            Console.Write("Ingresa una letra: ");
            char letra = Console.ReadLine()[0];

            juego.IntentarLetra(letra);
        }

        Console.WriteLine("Juego terminado");
    }
}