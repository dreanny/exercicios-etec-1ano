//Faça um programa que receba números consecutivos do usuário e os exiba, enquanto o número digitado for inferior a 3 dúzias.// 

            Console.WriteLine("Digite um número");
            int numero = Convert.ToInt32(Console.ReadLine());
            while (numero < (36))
            {
                Console.WriteLine("Número digitado: " + numero); 
                Console.WriteLine("Digite o próximo número");
            numero = Convert.ToInt32(Console.ReadLine());
            }
        
