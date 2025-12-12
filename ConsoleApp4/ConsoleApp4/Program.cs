using System;

class Program
{
    static void Main(string[] args)
    {
        Random gerador = new Random();
        int numeroSecreto = gerador.Next(1, 51);

        Console.WriteLine("---- PRIMEIRO PROJETO: Jogo de Adivinhação ----");

        int palpite;

        do
        {
            Console.WriteLine("\nTente adivinhar o número secreto (entre 1 e 50). Digite abaixo:");

            string entradaTexto = Console.ReadLine();
            palpite = Convert.ToInt32(entradaTexto);

            if (palpite == numeroSecreto)
            {
                Console.WriteLine("SEU PALPITE ESTÁ CERTO! Parabéns!");
            }
            else if (palpite < numeroSecreto)
            {
                Console.WriteLine("Dica: É um número MAIOR que você deve chutar.");
            }
            else
            {
                Console.WriteLine("Dica: É um número MENOR que você deve chutar.");
            }

        } while (palpite != numeroSecreto);

        Console.WriteLine("\nFim de jogo. Pressione Enter para sair.");
        Console.ReadKey();
    }
}