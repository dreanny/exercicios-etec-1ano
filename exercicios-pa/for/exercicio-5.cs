//Escreva um programa que leia as notas de duas provas e de um trabalho para cada um dos 80 alunos de uma turma. Para cada aluno, o programa deve calcular e exibir a média aritmética final das três avaliações.//
            for (int alunos = 1; alunos < 81; alunos++)
            {
                Console.WriteLine("Aluno " + alunos + " - Qual a nota da primeira prova?");
                double prova1 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Qual a nota da segunda prova?");
                double prova2 = Convert.ToDouble(Console.ReadLine());
                Console.WriteLine("Qual a nota do trabalho?");
                double trabalho = Convert.ToDouble(Console.ReadLine());

                double media = (prova1 + prova2 + trabalho) / 3;
                Console.WriteLine("Média final = " + media);

            }

        }
    }
}
