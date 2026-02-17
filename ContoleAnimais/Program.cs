using ContoleAnimais;

Console.WriteLine("Controle de Animais");

Console.WriteLine("Digite o nome de 5 animais:");
List<Animal> listaAnimais = new List<Animal>();

for (int i = 0; i < 5; i++){
    
    Console.WriteLine($"Animal {i + 1}:");
    string nome = Console.ReadLine();
    Console.WriteLine("Digite a espécie do animal:");
    string especie = Console.ReadLine().ToUpper();
    Animal animal = new Animal();

    if(especie != "CACHORRO" && especie != "GATO" && especie != "PEIXE")
    {
        animal.AdicionarAnimal(nome, "PEIXE");  
        listaAnimais.Add(animal);
    }
    else
    {
        animal.AdicionarAnimal(nome, especie);  
        listaAnimais.Add(animal);
    }    
}

foreach (var item in listaAnimais)
{
    Console.WriteLine($"Nome: {item.Nome}, Espécie: {item.Especie}");
}

int contadorCachorro = 0;
int contadorGato = 0;
int contadorPeixe = 0;
foreach (var item in listaAnimais.Select(a => new { a.Nome, a.Especie }))
{  
    
    if (item.Especie == "CACHORRO")
    {
        contadorCachorro++;            
    }   
    else if (item.Especie == "GATO")
    {
            contadorGato++;
    }
    else if (item.Especie == "PEIXE")
    {
            contadorPeixe++;
    } 
}

Console.WriteLine($"Quantidade de Cachorros: {contadorCachorro}");
Console.WriteLine($"Quantidade de Gatos: {contadorGato}");
Console.WriteLine($"Quantidade de Peixes: {contadorPeixe}");

