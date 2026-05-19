using Clase_ICDIA_Unidad4.Modelos;

namespace Clase_ICDIA_Unidad4.Handlers;

public class LogicaAhorcado
{
    private Ahorcado juego_ahorcado;

    public LogicaAhorcado(string palabra)
    {
        juego_ahorcado = new Ahorcado(palabra);
    }

    public void IntentarLetra(char letra)
    {
        bool encontrada = false;

        for (int i = 0; i < juego_ahorcado.PalabraAAdivinar.Length; i++)
        {
            if (juego_ahorcado.PalabraAAdivinar[i] == letra)
            {
                juego_ahorcado.LetrasEncontradas[i] = letra;
                encontrada = true;
            }
        }

        if (!encontrada)
        {
            juego_ahorcado.Vidas--;
        }

        juego_ahorcado.LetrasUtilizadas.Add(letra);
    }

    public bool IsFinished()
    {
        return juego_ahorcado.Vidas == 0 || juego_ahorcado.VerificarPalabraAdivinada();
    }

    public void MostrarEstado()
    {
        Console.WriteLine("Palabra: " + string.Join(" ", juego_ahorcado.LetrasEncontradas));
        Console.WriteLine("Vidas: " + juego_ahorcado.Vidas);
    }
}