using System;
using System.Collections.Generic;

namespace Atividade1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========== EXECUTANDO TESTES SEPARADOS ==========");

            ExecutarTeste1();
            ExecutarTeste2();
            ExecutarTeste3();
            ExecutarTeste4();
            ExecutarTeste5();
            ExecutarTeste6();

            Console.WriteLine("\n=================================================");
            Console.WriteLine("Todos os testes foram concluídos. Pressione ENTER.");
            Console.ReadLine();
        }

        // --- MÉTODOS DE TESTE SEPARADOS ---

        static void ExecutarTeste1()
        {
            Console.WriteLine("\n[ATIVIDADE 1 - Cesta Genérica]");
            Cesta<string> frutas = new Cesta<string>();
            frutas.AdicionarItem("Maçã");
            frutas.AdicionarItem("Pêra");
            frutas.ListarItens();
            frutas.RemoverItem("Maçã");
            Console.WriteLine("Após remover Maçã:");
            frutas.ListarItens();
        }

        static void ExecutarTeste2()
        {
            Console.WriteLine("\n[ATIVIDADE 2 - Herança e Polimorfismo]");
            Cliente c = new Cliente { Nome = "Emilly", Idade = 20, CPF = "111.222.333-00", LimiteCredito = 5000 };
            Funcionario f = new Funcionario { Nome = "Carlos", Idade = 30, CPF = "444.555.666-11", Cargo = "Gerente" };
            
            c.ExibirCadastro();
            f.ExibirCadastro();
        }

        static void ExecutarTeste3()
        {
            Console.WriteLine("\n[ATIVIDADE 3 - Arquivos e Interfaces]");
            ArquivoTexto txt = new ArquivoTexto();
            txt.Abrir();
            txt.Ler();
            txt.Compactar();
            txt.Fechar();
        }

        static void ExecutarTeste4()
        {
            Console.WriteLine("\n[ATIVIDADE 4 - Pilha e Fila Genéricas]");
            Pilha<int> p = new Pilha<int>();
            p.Empilhar(10); p.Empilhar(20);
            p.Mostrar();
            Console.WriteLine($"Desempilhando: {p.Desempilhar()}");

            Fila<string> fila = new Fila<string>();
            fila.Adicionar("Primeiro"); fila.Adicionar("Segundo");
            fila.Mostrar();
        }

        static void ExecutarTeste5()
        {
            Console.WriteLine("\n[ATIVIDADE 5 - Sistema Bancário]");
            ContaCorrente cc = new ContaCorrente();
            cc.Depositar(100);
            cc.Sacar(20); // Deve cobrar taxa de 0.50
            Console.WriteLine($"Saldo Conta Corrente: {cc.Saldo:C}");

            ContaPoupanca cp = new ContaPoupanca();
            cp.Depositar(1000);
            cp.AplicarTaxa(); // Aplica juros
            Console.WriteLine($"Saldo Poupança: {cp.Saldo:C}");
        }

        static void ExecutarTeste6()
        {
            Console.WriteLine("\n[ATIVIDADE 6 - Validação de Produtos]");
            CadastroProduto cad = new CadastroProduto();
            Eletronico tv = new Eletronico { Preco = 2000 };
            Roupa camisa = new Roupa { Tamanho = "XG" }; // Inválida (só aceita P, M, G)

            Console.Write("Validando TV: "); cad.ValidarESalvar(tv);
            Console.Write("Validando Camisa XG: "); cad.ValidarESalvar(camisa);
        }
    }

    // --- IMPLEMENTAÇÃO DAS CLASSES (O "CORPO" DO PROJETO) ---

    // 1. Cesta
    public class Cesta<T> {
        private List<T> itens = new List<T>();
        public void AdicionarItem(T i) => itens.Add(i);
        public void RemoverItem(T i) => itens.Remove(i);
        public void ListarItens() => Console.WriteLine("Cesta: " + string.Join(", ", itens));
    }

    // 2. Cadastro
    public class Pessoa {
        public string Nome, CPF; public int Idade;
        public virtual void ExibirCadastro() => Console.WriteLine($"- {Nome} ({CPF})");
    }
    public class Cliente : Pessoa {
        public decimal LimiteCredito;
        public override void ExibirCadastro() => Console.WriteLine($"- Cliente: {Nome}, Limite: {LimiteCredito:C}");
    }
    public class Funcionario : Pessoa {
        public string Cargo;
        public override void ExibirCadastro() => Console.WriteLine($"- Funcionario: {Nome}, Cargo: {Cargo}");
    }

    // 3. Arquivos
    public interface ICompressao { void Compactar(); }
    public abstract class Arquivo {
        public abstract void Abrir(); public abstract void Ler(); public abstract void Fechar();
    }
    public class ArquivoTexto : Arquivo, ICompressao {
        public override void Abrir() => Console.WriteLine("TXT Aberto.");
        public override void Ler() => Console.WriteLine("Conteúdo Lido.");
        public override void Fechar() => Console.WriteLine("Arquivo Fechado.");
        public void Compactar() => Console.WriteLine("Arquivo Compactado.");
    }

    // 4. Estruturas
    public class Pilha<T> {
        private List<T> l = new List<T>();
        public void Empilhar(T i) => l.Add(i);
        public T Desempilhar() { T i = l[l.Count-1]; l.RemoveAt(l.Count-1); return i; }
        public void Mostrar() => Console.WriteLine("Pilha: " + string.Join(" <- ", l));
    }
    public class Fila<T> {
        private List<T> l = new List<T>();
        public void Adicionar(T i) => l.Add(i);
        public void Mostrar() => Console.WriteLine("Fila: " + string.Join(" -> ", l));
    }

    // 5. Banco
    public class ContaBancaria {
        public decimal Saldo { get; protected set; }
        public void Depositar(decimal v) => Saldo += v;
        public virtual void Sacar(decimal v) => Saldo -= v;
        public virtual void AplicarTaxa() { }
    }
    public class ContaCorrente : ContaBancaria {
        public override void Sacar(decimal v) => base.Sacar(v + 0.50m);
        public override void AplicarTaxa() => Saldo -= 15;
    }
    public class ContaPoupanca : ContaBancaria {
        public override void AplicarTaxa() => Saldo += Saldo * 0.005m;
    }

    // 6. Validador
    public interface IValidador { bool Validar(); }
    public class Eletronico : IValidador {
        public decimal Preco;
        public bool Validar() => Preco > 0;
    }
    public class Roupa : IValidador {
        public string Tamanho;
        public bool Validar() => Tamanho == "P" || Tamanho == "M" || Tamanho == "G";
    }
    public class CadastroProduto {
        public void ValidarESalvar(IValidador p) => Console.WriteLine(p.Validar() ? "Salvo!" : "Dados Inválidos.");
    }
}