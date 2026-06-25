using System;

class Program
{
    static void Main()
    {
        double[] faturamento = new double[10];
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("0 - Finalizar o dia");
            Console.WriteLine("1 - Registrar entrega");
            Console.WriteLine("2 - Listar faturamentos");
            Console.WriteLine("3 - Listar comissões");
            Console.WriteLine("4 - Motoboy destaque");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            if (opcao == 1)
            {
                Console.Write("Número do motoboy (1 a 10): ");
                int moto = int.Parse(Console.ReadLine());

                if (moto >= 1 && moto <= 10)
                {
                    Console.Write("Valor da entrega: R$ ");
                    double valor = double.Parse(Console.ReadLine());

                    faturamento[moto - 1] += valor;
                }
            }

            else if (opcao == 2)
            {
                double total = 0;

                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine($"Moto: {i + 1} - R$ {faturamento[i]:F2}");
                    total += faturamento[i];
                }

                Console.WriteLine($"Total: R$ {total:F2}");
            }

            else if (opcao == 3)
            {
                double totalComissao = 0;

                for (int i = 0; i < 10; i++)
                {
                    double comissao = faturamento[i] * 0.10;
                    Console.WriteLine($"Moto: {i + 1} - Comissão: R$ {comissao:F2}");
                    totalComissao += comissao;
                }

                Console.WriteLine($"Total de comissões: R$ {totalComissao:F2}");
            }

            else if (opcao == 4)
            {
                int melhorMoto = 0;
                double maior = faturamento[0];

                for (int i = 1; i < 10; i++)
                {
                    if (faturamento[i] > maior)
                    {
                        maior = faturamento[i];
                        melhorMoto = i;
                    }
                }

                Console.WriteLine($"Moto que mais faturou: {melhorMoto + 1} - R$ {maior:F2}");
            }
        }

        Console.WriteLine("Programa finalizado.");
    }
}