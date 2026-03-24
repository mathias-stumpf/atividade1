using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova2
{
    public abstract class Conta
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        public double Saldo { get; set; }

        public void Depositar(double valor)
        {
            Saldo += valor;
        }

        public void Sacar(double valor)
        {
            Saldo -= valor;
        }

        public void ExibirSaldo()
        {
            Console.WriteLine(Saldo);
        }

        public abstract void CalcularTaxa(double valor);

        public void Validarsaque(double valor)
        {
            if (Saldo >= valor)
            {
                Console.WriteLine("Saque feito");
            }
            else
            {
                Console.WriteLine("Saldo insuficente");

            }
        }



    }
}