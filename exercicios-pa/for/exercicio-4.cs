//Escreva um programa que leia o tempo de serviço (em anos) e o número de faltas de 10 funcionários (identificados pelo número de prontuário de 1 a 10). O programa deve calcular e exibir a pontuação de cada funcionário seguindo as regras://
//• Se o funcionário tiver 10 anos ou mais de trabalho E no máximo 5 faltas, sua pontuação será 10 menos a quantidade de faltas.//
//• Caso contrário, sua pontuação será 0.//
        
    for (int prontuario = 1; prontuario < 11; prontuario++)
            {
                Console.WriteLine("Funcionário " + prontuario + " - Quantos anos de trabalho?");
                int anos = (Convert.ToInt32(Console.ReadLine()));
                Console.WriteLine("Quantas faltas?");
                int faltas = (Convert.ToInt32(Console.ReadLine()));
                int pontuacao;

                {
                    if (anos >= 10 && faltas <= 5)
                    {
                        pontuacao = 10 - faltas;
                        Console.WriteLine("Pontuação = " + pontuacao);
                    }
                    else
                    {
                        pontuacao = 0;

                        Console.WriteLine("Pontuação = " + pontuacao);

                    }
                }

            }
        }
    }
}
