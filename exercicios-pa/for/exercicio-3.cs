//Escreva um programa que leia o salário de 100 funcionários e calcule o novo salário com reajuste de acordo com as seguintes regras://
//• Salários acima de R$ 25.000,00: aumento de 20%;//
//• Salários entre R$ 10.000,00 e R$ 25.000,00 (inclusive): aumento de 30%;//
//• Salários abaixo de R$ 10.000,00: aumento de 55%.//
//Ao final de cada leitura, exiba o salário reajustado.//


for (int funcionarios  = 1; funcionarios < 101; funcionarios++)
            {
                Console.WriteLine("Funcionário " + funcionarios + " - Qual o seu salário?");
                double salario = Convert.ToDouble(Console.ReadLine());

                double reajuste;
                if (salario > 25000)
                {
                    reajuste = salario * 1.20;
                    Console.WriteLine("O salário com reajuste é de " + reajuste);
                }
                else if (salario >= 10000 && salario <= 25000)
                {
                    reajuste = salario * 1.30;
                    Console.WriteLine("O salário com reajuste é de " + reajuste);

                }
                else
                {
                    reajuste = salario * 1.55;
                    Console.WriteLine("O salário com reajuste é de " + reajuste);

                }
            }

        }
    }
}
