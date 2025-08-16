using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto2
{
    public class Aluno
    {
        public long ra;
        public string? nome;
        public string? curso;
        public int idade;
        public string? email;
      

        public void matricular()
        {
            Console.WriteLine("Aluno matriculado!");
        }

        public void solicitarDocumento()
        {
            Console.WriteLine("Pedido de matrícula aceito!");
        }

        public void fazerProva()
        {
            Console.WriteLine("Aluno realizando prova!");
        }

        public void estagiar()
        {
            Console.WriteLine("Aluno iniciou estágio!");
        }

        public void finalizarCurso()
        {
            Console.WriteLine("Aluno finalizou o curso de ADS!");
        }
    }
}