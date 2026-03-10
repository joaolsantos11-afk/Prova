using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public class program 
    {
        public static void Main(string[] args)
        {
            Funcionario gerente = new Gerente();
            gerente.BaterPonto("João");
            gerente.ReceberPagamento();
            gerente.Calcularbonificacao();

            Console.WriteLine("--------");

            Funcionario desenvolvedor = new Desenvolvedor();
            desenvolvedor.BaterPonto("Pedro");
            desenvolvedor.ReceberPagamento();
            desenvolvedor.Calcularbonificacao();


        }
    }
}