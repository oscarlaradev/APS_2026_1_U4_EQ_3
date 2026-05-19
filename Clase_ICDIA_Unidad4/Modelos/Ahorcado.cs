namespace Clase_ICDIA_Unidad4.Modelos;

public class Ahorcado
{
    private int vidas;
    private string palabra_a_adivinar;
    private char[] letras_encontradas;
    private List<char> letras_utilizadas;

    public string PalabraAAdivinar
    {
        get => palabra_a_adivinar;
        set => palabra_a_adivinar = value;
    }

    public int Vidas
    {
        get => vidas;
        set => vidas = value;
    }

    public char[] LetrasEncontradas
    {
        get => letras_encontradas;
        set => letras_encontradas = value;
    }

    public List<char> LetrasUtilizadas
    {
        get => letras_utilizadas;
        set => letras_utilizadas = value;
    }
    
    public Ahorcado(string palabra)
    {
        PalabraAAdivinar = palabra;
        Vidas = 6;

        letras_encontradas = new char[palabra.Length];
        letras_utilizadas = new List<char>();

        for (int i = 0; i < palabra.Length; i++)
        {
            letras_encontradas[i] = '_';
        }
    }

    public bool VerificarPalabraAdivinada()
    {
        return new string(letras_encontradas) == palabra_a_adivinar;
    }
}