using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace Exercicio1
{
    class Program
    {
        static void Main(string[] args)
        {
            Cachorro dog = new Cachorro("Rex", 30);
            dog.EmitirSom();  // Método herdado
            Gato gato = new Gato("Garfield", 25);
            gato.EmitirSom();
            Passaro passaro = new Passaro("Lindo", 30);
            passaro.EmitirSom();
        }
    }

    public class Animal
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public virtual void EmitirSom() => Console.WriteLine("Emitir som");
        public Animal(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
        }

    }
    public class Cachorro : Animal
    {
        public Cachorro(string nome, int idade) : base(nome, idade)
        {
        }
        public override void EmitirSom() => Console.WriteLine("Au au!");
    }

    public class Gato : Animal
    {
        public Gato(string nome, int idade) : base(nome, idade)
        {
        }
        public override void EmitirSom() => Console.WriteLine("Miau, Miau!!!");
    }

    public class Passaro : Animal
    {
        public Passaro(string nome, int idade) : base(nome, idade)
        {
        }
        public override void EmitirSom() => Console.WriteLine("Piu, Piu!!!");


    }
}