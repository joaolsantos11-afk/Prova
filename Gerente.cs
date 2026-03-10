using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Gerente : Funcionario
    {
        public override void Calcularbonificacao()
        {
            Console.WriteLine("Você é um gerente e recebeu uma bonificação");
        }
    }
}