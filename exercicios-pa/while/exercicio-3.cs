
//Calcular e imprimir X para X = A + B, enquanto A for positivo.//
            Console.WriteLine("Digite um número A");
            double a = Convert.ToDouble(Console.ReadLine());
        while (a>0)
            {
            Console.WriteLine("Digite um número B");
            double b = Convert.ToDouble(Console.ReadLine());

            double x = a + b;
            Console.WriteLine(a + "+" + b + "=" + x);

            Console.WriteLine("Digite outro número A");
            a = Convert.ToDouble(Console.ReadLine());
            }
            
      
