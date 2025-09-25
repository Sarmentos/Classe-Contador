using System;
using Atividade1.models;

public class Program
{
    public static void Main(string[] args)
    {
        var contador = new Contador();

        contador.Incrementar();
        contador.Incrementar();

        Console.WriteLine("Valor Atual",contador.GetValor());
        
        contador.Zerar();
        Console.WriteLine("Valor ápos zero", contador.GetValor());
    }
}