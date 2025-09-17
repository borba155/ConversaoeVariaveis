Console.WriteLine("Digite seu nome:");
string nome = Console.ReadLine();

Console.WriteLine("Digite sua idade:");
int idade = int.Parse(Console.ReadLine());

Console.WriteLine("Digite a cidade onde mora:");
string cidade = Console.ReadLine();

Console.WriteLine("Digite a área da Programação que mais gosta:");
string area = Console.ReadLine();

Console.WriteLine("Digite seus hobbies (separados por vírgula):");
string hobbies = Console.ReadLine();

Console.WriteLine($"\nOlá, eu sou o {nome}! Tenho {idade} anos, moro em {cidade}, gosto de {area} e tenho os hobbies de: " +
    $"{hobbies}.");

Console.WriteLine("\nDigite uma letra:");
char letra = char.Parse(Console.ReadLine());
Console.WriteLine($"Você digitou a letra: {letra}");


Console.WriteLine("\nDigite o primeiro número:");
int num1 = int.Parse(Console.ReadLine());

Console.WriteLine("Digite o segundo número:");
int num2 = int.Parse(Console.ReadLine());

int soma = num1 + num2;
Console.WriteLine($"A soma de {num1} + {num2} = {soma}"); 