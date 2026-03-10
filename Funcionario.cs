using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Prova
{
    public abstract class Funcionario
    {
        public string Nome;
        private string CPF {get; set; }
        private int Registro {get; set; }
        private float Salario {get; set; }

        public void BaterPonto( string Nome)
        {
            Console.WriteLine( Nome + " acabou de bater o ponto!");
        }

        public void ReceberPagamento( )
        {
            
            Console.WriteLine( " Você recebeu seu salário");
        }

        public abstract void Calcularbonificacao();
       
    }
}