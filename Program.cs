Console.WriteLine("Olá, Mundo!");
Console.WriteLine("Minha primeira aplicação com C#");

//Variáveis no C#
string nome = "Giusepe";//String é usado para textos
int idade = 18;//Int para valores inteiros
double altura = 1.65;//Número com casas decimais e mais geral
decimal salario = 2500.50m;//Valores financeiros
bool matriculado = true;//Verdadeiro ou falso
char turma = 'A';//Um caractere

//Exibindo as váriaveis com interpolação no C#
Console.WriteLine($"Nome: {nome}");
Console.WriteLine($"Idade: {idade}");
Console.WriteLine($"Altura: {altura}");
Console.WriteLine($"Seu nome é {nome}, você tem {idade} anos e sua altura é {altura}");

//Entrada dos dados
Console.WriteLine("Digite seu nome: ");
string Aluno = Console.ReadLine();
//Saída/Exibir
Console.WriteLine($"O aluno se chama {Aluno}");

//Exemplo 02 - Conversões
Console.WriteLine("Digite sua idade: ");
//int age = int.Parse(Console.ReadLine()); Forma 01 - Erro quando é txt
bool converteu = int.TryParse(Console.ReadLine(), out int age);

if (converteu)
{
    Console.WriteLine($"O aluno tem {age} anos");
}
else
{
    Console.WriteLine($"Idade inválida");
}


//Operadores Aritméticos
int numero1 = 10;
int numero2 = 2;

Console.WriteLine(numero1 - numero2);
Console.WriteLine(numero1 + numero2);
Console.WriteLine(numero1 * numero2);
Console.WriteLine(numero1 / numero2);
Console.WriteLine(numero1 % numero2);


//Operadores Relacionais
Console.WriteLine(numero1 == numero2);
Console.WriteLine(numero1 != numero2);
Console.WriteLine(numero1 > numero2);
Console.WriteLine(numero1 < numero2);
Console.WriteLine(numero1 >= numero2);
Console.WriteLine(numero1 <= numero2);


//Operadores Lógicos : &&, !(Não ou Diferente) e ||(ou)
int Idade = 20;
bool possuiIngresso = true;

if(Idade >= 18 && possuiIngresso)
{
    Console.WriteLine("Entrada Autorizada");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.BackgroundColor = ConsoleColor.White;
}
else
{
    Console.WriteLine("Entrada Recusada");
}


bool professor = false;
bool administrador = true;

//Exemplo com Operador Lógico OU "||"
if(professor || administrador)
{
    Console.WriteLine("Acesso Permitido!");
}


//Condições Aninhadas
int Idades = 20;
bool TemIngresso = false;
if(Idades > 18)
{
    if (TemIngresso)
    {
        Console.WriteLine("Entrada Autorizada");
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.BackgroundColor = ConsoleColor.White;
    }
    else
    {
        Console.WriteLine("Compre O Ingresso!");
    }
}
else
{
    Console.WriteLine("Entrada Recusada");
}