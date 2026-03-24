using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace prova2
{
    public class ContaCorente : Conta
    {

        public override void CalcularTaxa(double valor)
        {
            Saldo -= valor * 0.01;
        }
    }
}