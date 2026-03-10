using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class Desenvolvedor : Funcionario
    {
        public override void Calcularbonificacao()
        {
            Console.WriteLine("Você é um desenvolvedor e recebeu uma bonificação");
        }
    }
}