namespace ScreenSound.Modelos;

internal class Avaliacao
{
    public Avaliacao(int nota)
    {
        if (nota <= 0) nota = 0;
        if (nota >= 10) nota = 10;
        Nota = nota;
    }

    public int Nota { get; }

	public static Avaliacao Parse(string texto)
	{
        if (string.IsNullOrEmpty(texto))
        {
            throw new ArgumentException("A nota não pode ser vazia.");
        }

        if (!int.TryParse(texto, out int nota))
        {
            throw new ArgumentException("A nota deve ser um número válido.");
        }

        return new Avaliacao(nota);
    }
}