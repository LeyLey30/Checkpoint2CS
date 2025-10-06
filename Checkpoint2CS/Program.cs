using System;
using System.Collections.Generic;

namespace ConceitosPOO
{
    /****************************************************************
     * 1. Conceitos fundamentais:
     * Explique, com suas próprias palavras, os quatro princípios básicos
     * da Orientação a Objetos: encapsulamento, herança, polimorfismo e
     * abstração. Para cada princípio, cite um exemplo simples em C# que
     * ilustre seu uso.
     ****************************************************************/

    // Encapsulamento
    // Proteger os dados internos de uma classe, controlando o acesso a eles.
    public class PessoaEncapsulada
    {
        private string nome; // atributo privado, não acessível diretamente de fora

        public void SetNome(string novoNome)
        {
            nome = novoNome;
        }

        public string GetNome()
        {
            return nome;
        }
    }

    // Herança
    // Reaproveitamento de código: uma classe herda de outra.
    public class Animal
    {
        public void Respirar()
        {
            Console.WriteLine("Animal respirando...");
        }
    }

    public class Cachorro : Animal
    {
        public void Latir()
        {
            Console.WriteLine("Cachorro latindo: Au Au!");
        }
    }

    // Polimorfismo
    // Permite que métodos com o mesmo nome tenham comportamentos diferentes.
    public class Forma
    {
        public virtual void Desenhar()
        {
            Console.WriteLine("Desenhando forma genérica...");
        }
    }

    public class Circulo : Forma
    {
        public override void Desenhar()
        {
            Console.WriteLine("Desenhando um círculo...");
        }
    }

    // Abstração
    // Expor apenas o essencial, escondendo detalhes desnecessários.
    public abstract class Pagamento
    {
        public abstract void Processar();
    }

    public class CartaoCredito : Pagamento
    {
        public override void Processar()
        {
            Console.WriteLine("Processando pagamento com cartão de crédito...");
        }
    }

    /****************************************************************
     * 2. Classe vs Objeto:
     * Descreva a diferença entre classe e objeto em C#.
     * Em seguida, escreva um pequeno trecho de código que declara uma
     * classe simples e cria uma instância (objeto) dessa classe.
     ****************************************************************/

    // Classe = molde/modelo
    // Objeto = instância real criada a partir desse molde
    public class Pessoa
    {
        public string Nome;
        public int Idade;
    }

    /****************************************************************
     * 3. Modificadores de acesso:
     * Explique o significado de public, private e protected.
     ****************************************************************/

    public class ExemploModificadores
    {
        public string Publico = "Acessível em qualquer lugar";
        private string Privado = "Acessível apenas nesta classe";
        protected string Protegido = "Acessível nesta classe e em herdeiras";
    }

    /****************************************************************
     * 4. Sobrecarga e sobrescrita:
     * Defina sobrecarga (overloading) e sobrescrita (overriding) de métodos
     * em C#. Explique as diferenças e forneça um exemplo de código para cada.
     ****************************************************************/

    // Sobrecarga: mesmo nome, parâmetros diferentes, na mesma classe
    public class Calculadora
    {
        public int Somar(int a, int b)
        {
            return a + b;
        }

        public double Somar(double a, double b)
        {
            return a + b;
        }
    }

    // Sobrescrita: classe filha altera comportamento da classe base
    public class AnimalBase
    {
        public virtual void FazerSom()
        {
            Console.WriteLine("Som genérico de animal...");
        }
    }

    public class Gato : AnimalBase
    {
        public override void FazerSom()
        {
            Console.WriteLine("Miau!");
        }
    }

    /****************************************************************
     * 5. Classe Livro:
     * Crie uma classe com propriedades, construtor e método para exibir
     * as informações formatadas. Depois, demonstre seu uso no Main.
     ****************************************************************/

    public class Livro
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int AnoPublicacao { get; set; }

        public Livro(string titulo, string autor, int ano)
        {
            Titulo = titulo;
            Autor = autor;
            AnoPublicacao = ano;
        }

        public void ExibirInformacoes()
        {
            Console.WriteLine($"{Titulo} – {Autor} ({AnoPublicacao})");
        }
    }

    /****************************************************************
     * 6. Hierarquia de veículos e polimorfismo:
     * Classe base Veiculo com método virtual Acelerar.
     * Três classes derivadas sobrescrevem o método.
     * Demonstrar polimorfismo com lista no Main.
     ****************************************************************/

    public class Veiculo
    {
        public virtual void Acelerar()
        {
            Console.WriteLine("Veículo acelerando...");
        }
    }

    public class Carro : Veiculo
    {
        public override void Acelerar()
        {
            Console.WriteLine("Carro acelerando rapidamente...");
        }
    }

    public class Caminhao : Veiculo
    {
        public override void Acelerar()
        {
            Console.WriteLine("Caminhão acelerando lentamente...");
        }
    }

    public class Moto : Veiculo
    {
        public override void Acelerar()
        {
            Console.WriteLine("Moto acelerando com agilidade...");
        }
    }

    /****************************************************************
     * Main: demonstração de todos os conceitos e exemplos acima
     ****************************************************************/

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. Princípios da POO ===");
            PessoaEncapsulada pEnc = new PessoaEncapsulada();
            pEnc.SetNome("Wesley");
            Console.WriteLine("Nome encapsulado: " + pEnc.GetNome());

            Cachorro dog = new Cachorro();
            dog.Respirar();
            dog.Latir();

            Forma f = new Forma();
            f.Desenhar();

            Forma c = new Circulo();
            c.Desenhar();

            Pagamento pagamento = new CartaoCredito();
            pagamento.Processar();

            Console.WriteLine("\n=== 2. Classe vs Objeto ===");
            Pessoa p = new Pessoa();
            p.Nome = "João";
            p.Idade = 30;
            Console.WriteLine($"{p.Nome}, {p.Idade} anos");

            Console.WriteLine("\n=== 4. Sobrecarga vs Sobrescrita ===");
            Calculadora calc = new Calculadora();
            Console.WriteLine("Soma int: " + calc.Somar(2, 3));
            Console.WriteLine("Soma double: " + calc.Somar(2.5, 3.7));

            Gato g = new Gato();
            g.FazerSom();

            Console.WriteLine("\n=== 5. Classe Livro ===");
            Livro livro = new Livro("Dom Casmurro", "Machado de Assis", 1899);
            livro.ExibirInformacoes();

            Console.WriteLine("\n=== 6. Hierarquia de Veículos ===");
            List<Veiculo> veiculos = new List<Veiculo>
            {
                new Carro(),
                new Caminhao(),
                new Moto()
            };

            foreach (var v in veiculos)
            {
                v.Acelerar();
            }
        }
    }
}
