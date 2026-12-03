//Escreva um programa que pergunte ao usuário quantos produtos ele comprou. Em seguida, leia o valor inteiro de cada produto e, ao final, exiba o valor total da compra.//
{

     int total = 0;
     Console.WriteLine("Digite quantos produtos você comprou");
     int qtdcompras = Convert.ToInt32(Console.ReadLine());
     for (int i = 0; i < qtdcompras; i++)
     {
         Console.WriteLine("Digite o valor do produto");
         int valorcompra = Convert.ToInt32(Console.ReadLine());

         total = total + valorcompra;
     }
     Console.WriteLine("O total ficou " + total);
 }
