
namespace ContoleAnimais;
public class Animal
{
    public string Nome { get; set; }
    public string Especie { get; set; }

    public Animal(string nome, string especie)
    {
        Nome = nome.Trim().ToUpper();
        Especie = especie.Trim().ToUpper();
    }
}
