using System;

namespace Atividade
{

    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Inforar Nome");
            string nome = Console.ReadLine();
            Console.WriteLine("Inforar Endereço");
            string endereco = Console.ReadLine();

            Console.WriteLine("Para Pessoa Fisica digite (f) e Jurídica (j)");
            string tipo = Console.ReadLine();

            if (tipo == "f")
            {

                PessoaFisica pf = new PessoaFisica();

                pf.Nome = nome;
                pf.Endereco = endereco;

                Console.WriteLine("Inforar CPF");
                pf.Cpf = Console.ReadLine();
                Console.WriteLine("Inforar RG");
                pf.Rg = Console.ReadLine();

                Console.WriteLine("Valor da Compra");
                pf.Valor = float.Parse(Console.ReadLine());

                pf.PagarImposto(pf.Valor);

                Console.WriteLine("Nome: " + pf.Nome);
                Console.WriteLine("Endereço: " + pf.Endereco);
                Console.WriteLine("CPF: " + pf.Cpf);
                Console.WriteLine("RG: " + pf.Rg);
                Console.WriteLine("Valor da Compra: " + pf.Valor.ToString("C"));
                Console.WriteLine("Valor do Imposto: " + pf.ValorImposto.ToString("C"));
                Console.WriteLine("total a pagar: " + pf.Total.ToString("C"));

            }
            else if (tipo == "j")
            {
                PessoaJuridica pj = new PessoaJuridica();

                pj.Nome = nome;
                pj.Endereco = endereco;

                Console.WriteLine("Inforar CNPJ");
                pj.Cnpj = Console.ReadLine();
                Console.WriteLine("Inforar Incrição Estadual");
                pj.Ie = Console.ReadLine();

                Console.WriteLine("Valor da Compra");
                pj.Valor = float.Parse(Console.ReadLine());

                pj.PagarImposto(pj.Valor);

                Console.WriteLine("Nome: " + pj.Nome);
                Console.WriteLine("Endereço: " + pj.Endereco);
                Console.WriteLine("CNPJ: " + pj.Cnpj);
                Console.WriteLine("IE: " + pj.Ie);
                Console.WriteLine("Valor da Compra: " + pj.Valor.ToString("C"));
                Console.WriteLine("Valor do Imposto: " + pj.ValorImposto.ToString("C"));
                Console.WriteLine("total a pagar: " + pj.Total.ToString("C"));
            }
            else
            {
                Console.WriteLine("Valor informado de forma incorreta!");
            }

            
        }

    }
}
