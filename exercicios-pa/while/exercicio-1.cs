//Escreva um programa que leia vários números inteiros digitados pelo usuário até que ele digite 0. Ao final, o programa deve mostrar a soma de todos os números digitados.//


{
    int numero = 1;
    int soma = 0;

    while (numero != 0)
    {

        Console.WriteLine("Digite um número:");
      numero = Convert.ToInt32  (Console.ReadLine());

        soma = soma + numero;

    }
                Console.WriteLine("A soma foi " + soma);

}
