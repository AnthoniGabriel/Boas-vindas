using System.Security.Cryptography.X509Certificates;

namespace Boas_vindas;

public class Program
{
    public static void Main()
    {
        Console.Write("Por favor, insira seu nome: ");

        string nome = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(nome))
        {
            string mensagemBoasVindas = $"\nOlá, {nome}! Seja muito bem-vindo(a)!";

            Console.WriteLine(mensagemBoasVindas);

        }
        else
        {
            Console.WriteLine("\nO nome não foi inserido.");
        }


    }



}