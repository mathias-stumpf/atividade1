using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova2
{
    public class Contapou : Conta
    {
        public override void CalcularTaxa(double valor)
        {
            Saldo += valor * 0.05;
        }
    }
}