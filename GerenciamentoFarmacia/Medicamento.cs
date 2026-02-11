using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GerenciamentoFarmacia
{
    public abstract class Medicamento
    {
        public string NomeMedicamento { get; set; }
        public string CodigoBarras { get; set; }
        public string Fabricante { get; set; }
        public DateOnly DataValidade { get; set; }
        public int Id { get; set; }
        public int QuantidadeEstoque { get; set; }

        public Medicamento(string nome, string codigo, string fabricante, DateOnly data, int id, int quantidade)
        {
            NomeMedicamento = nome;
            CodigoBarras = codigo;
            Fabricante = fabricante;
            DataValidade = data;
            Id = id;
            QuantidadeEstoque = quantidade;
        }
        public abstract double CalcularPrecoVenda();
        public virtual void ExibirDetalhes()
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"ID: {Id} | Nome: {NomeMedicamento}");
            Console.WriteLine($"Fabricante: {Fabricante}");
            Console.WriteLine($"Codigo Barras: {CodigoBarras}");
            Console.WriteLine($"Validade: {DataValidade}");
            Console.WriteLine($"Quantidade em estoque: {QuantidadeEstoque}");
            if(QuantidadeEstoque > 0)
                Console.WriteLine("Status: Em estoque"); 
            else
                Console.WriteLine("Status: Fora de estoque")

            DateOnly check = DateOnly.FromDateTime(DateTime.Now);
            if (DataValidade < check)
            {
                Console.WriteLine("Medicamento vencido!!!!!!");
            }
            else if (DataValidade <= check.AddDays(30))
            {
                Console.WriteLine("Medicamento proximo do vencimento!!!!!");
            }
        }
    }
}
