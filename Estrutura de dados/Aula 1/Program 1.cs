using System.Globalization;

Console.WriteLine("Olá,Mundo!");
Console.WriteLine("");
Console.WriteLine("Informe seu nome: ");

// ? -> operador nullable, indica que a variável pode receber valor nulo.
string? name =
    Console.ReadLine ();

Console.WriteLine(
    $"Seja Bem-vindo {name}"
);

//Declarando vetor:

//Declarado, sem inicialização 
int[] numbers;

//inicializando vetor
numbers = new int[5]; //( 5 posições)

//Atribuindo valores:
numbers[0] = 1;
numbers[1] = 2;
numbers[2] = 3;
numbers[3] = 4;
numbers[4] = 5;

//Declarando e inicializando com valores

int[] numbers3 =
  new int[] { 1, 2, 3, 4, 5 };

int[] numbers4 = { 1, 2, 3, 4, 5 };

//Preenchendo um vetor com os 12 meses do ano:

string[] months = new string[12];

for (int i = 1; i <= 12; i++)
{
    DateTime FirstDay =
    new DateTime(DateTime.Now.Year, i, 1);
    string monthName =
    FirstDay.ToString("MMMM", CultureInfo.CreateSpecificCulture("en"));

    months[i - 1] = monthName;
}

foreach (var month in months)
{
    Console.WriteLine(month);
}

//Array multi-dimensional 

//duas dimensões
int[,] numbers52 = new int[5, 2];

//3 dimensões 
int[,,] numbers543 = new int[5, 4, 3];

//Inicializando matriz valorada 

int[,] numbernnd = new int[,]
{
    {1,2,-9},
    {5,7,10},
    {6,115,54}
};

//Também podemos acessar a matriz da seguinte maneira: 

int myNumber = nmb[2,1];
Console.WriteLine("Imprimindo valor da matriz");
Console.WriteLine(myNumber);


