using ContoleAnimais;

Console.WriteLine("Controle de Animais\nDigite o nome e espécie de 5 animais:");
var listaAnimais = new List<Animal>();
string[] especiesValidas = { "CACHORRO", "GATO", "PEIXE" };

for (int i = 0; i < 5; i++)
{
    Console.Write($"Animal {i + 1} - Nome: ");
    string nome = Console.ReadLine();
    Console.Write("Espécie: ");
    string especie = Console.ReadLine();
    especie = especiesValidas.Contains(especie.Trim().ToUpper()) ? especie : "PEIXE";
    listaAnimais.Add(new Animal(nome, especie));
}

foreach (var animal in listaAnimais)
    Console.WriteLine($"Nome: {animal.Nome}, Espécie: {animal.Especie}");

Console.WriteLine($"Quantidade de Cachorros: {listaAnimais.Count(a => a.Especie == "CACHORRO")}");
Console.WriteLine($"Quantidade de Gatos: {listaAnimais.Count(a => a.Especie == "GATO")}");
Console.WriteLine($"Quantidade de Peixes: {listaAnimais.Count(a => a.Especie == "PEIXE")}");
