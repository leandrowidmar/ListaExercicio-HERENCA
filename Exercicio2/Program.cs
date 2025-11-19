using System.Drawing;
using System.Runtime.CompilerServices;

namespace Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {


            Gerente leandro = new Gerente("Leandro Widmar", 8000.00m, " 15/05/2015 ");

            //Desenvolvedor pedro = new Desenvolvedor("Joana Silva", 12000.00m, "2018, 5, 15");


            Console.WriteLine("=== Relatório de Funcionários e Bônus ===");
            Console.WriteLine("----------------------------------------");

            
                leandro.ExibirInformacoes();
            


            //Classe Base: Funcionario

            //Properties: Nome, Salario, DataAdmissao
            //Método: CalcularBonus() → retorna 10 % do salário
            //Classes Derivadas:

            //Gerente: Bonus de 20 % +R$ 1000 fixo
            //Desenvolvedor: Bonus de 15 % +(HorasExtras * 50)
            //Requisitos:

            //Use base para chamar construtor

            //Override CalcularBonus()
            //Método ExibirInformacoes() em todas



        }
    }

    public class Funcionario
    {
        public string Nome { get; set; }
        public decimal Salario { get; set; }
        public string DataAdmissao { get; set; }

        public Funcionario(string nome, decimal salario, string dataAdmissao)
        {
            Nome = nome;
            Salario = salario;
            DataAdmissao = dataAdmissao;
        }
        public virtual void CalcularBonus(decimal BonusPorcentagem, decimal calcularSalario)
        {
            BonusPorcentagem = Salario * 0.10m;

            calcularSalario = Salario + BonusPorcentagem;

            Console.WriteLine($"Seu Boonus é de: {BonusPorcentagem}");
            Console.WriteLine($"Seu salário com o bonus ficou: {calcularSalario}");
        }
        public virtual void ExibirInformacoes()
        {
            Console.WriteLine($"Funcionário: {Nome} ({this.GetType().Name})");
            Console.WriteLine($"Salário Base: R$ {Salario:N2}");
            Console.WriteLine($"Admissão: {DataAdmissao:dd/MM/yyyy}");
        }
    }

    public class Gerente : Funcionario
    { 
    public Gerente(string nome, decimal salario, string dataAdmissao) : base(nome, salario, dataAdmissao) 
        {

        }
        public override void CalcularBonus(decimal BonusPorcentagem, decimal calcularSalario)
        {
            base.CalcularBonus(BonusPorcentagem, calcularSalario);

            BonusPorcentagem = Salario * 0.20m;
            calcularSalario = Salario + BonusPorcentagem + 1000.00m;

            Console.WriteLine($"Seu Boonus é de: {BonusPorcentagem} + R$ 1000,00 fIXOS");
            Console.WriteLine($"Seu salário com o bonus ficou: {calcularSalario}");
        }

    }

    //public class Desenvolvedor : Funcionario
    //{
    //    public int HorasExtras { get; set; }

    //    public Desenvolvedor(string nome, decimal salario, string dataAdmissao, int horasExtras) : base(nome, salario, dataAdmissao)
    //    {
    //        this.HorasExtras = horasExtras;
    //    }
    //    public override void CalcularBonus(decimal BonusPorcentagem, decimal calcularSalario)
    //    {
    //        base.CalcularBonus(BonusPorcentagem, calcularSalario);


    //    }
 
          //decimal bonusBase = Salario * 0.15m;
            //decimal bonusHoras = HorasExtras * 50.00m;
            //return bonusBase + bonusHoras;

        
    }


    

