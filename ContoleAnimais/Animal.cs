namespace ContoleAnimais;

public class Animal
{
    private string nome;
    public string Nome
    {
        get { return nome; }
        set { nome = value.ToUpper(); }
    }

    private string especie;
    public string Especie
    {
        get { return especie; }
        set { especie = value.ToUpper(); }
    }

    public void AdicionarAnimal(string nome, string especie)
    {
        this.nome = nome;
        this.especie = especie;
    }

    public void ExibirAnimais()
    {
        Console.WriteLine($"Nome: {nome}, Espécie: {especie}");
    }
}
