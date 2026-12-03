//Escreva um programa que calcule e exiba o valor da imagem (\(Y\)) da função \(Y = 3X^2 + \frac{X}{2} - \frac{1}{5}\) para todos os valores inteiros do domínio (\(X\)) de 0 até 20.//
            for (double dominio = 0; dominio < 21; dominio++)
            { double imagem = 3 * dominio * dominio + (dominio / 2.0) - 1.0 / 5.0;
                Console.WriteLine("Na função Y = 3.X.X + 1.X/2 – 1/5, o domínio é " + dominio + " e a imagem é " + imagem);
            }
            
        }
    }
}
