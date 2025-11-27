using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace TabelaHashDoubleHash
{
    public class TabelaHashDoubleHash
    {
        private (string chave, string valor)[] tabela;
        private int capacidade;
        private int tamanho;
        private const string REMOVIDO = "$$REMOVIDO$$";

        public TabelaHashDoubleHash(int cap = 10)
        {
            capacidade = cap;
            tabela = new (string, string)[capacidade];
            tamanho = 0;
        }

       
        private int Hash1(string chave)
        {
            int hash = 0;
            foreach (char c in chave)
            {
                hash = (hash * 31) + c;
            }
            return Math.Abs(hash % capacidade);
        }

       
        private int Hash2(string chave)
        {
            int hash = 0;
            foreach (char c in chave)
            {
                hash = (hash * 17) + c;
            }
           
            return Math.Abs(hash % (capacidade - 1)) + 1;
        }

      
        private int DoubleHash(string chave, int tentativa)
        {
            int hash1 = Hash1(chave);
            int hash2 = Hash2(chave);
            return (hash1 + tentativa * hash2) % capacidade;
        }

        public void Inserir(string chave, string valor)
        {
            if (tamanho == capacidade)
            {
                Console.WriteLine("tabela cheia! não é possível inserir.");
                return;
            }

            if (string.IsNullOrEmpty(chave))
            {
                Console.WriteLine("erro: chave vazia!");
                return;
            }

            int tentativa = 0;
            int indice;

            do
            {
                indice = DoubleHash(chave, tentativa);

               
                if (tabela[indice].chave == null || tabela[indice].chave == REMOVIDO)
                {
                    tabela[indice] = (chave, valor);
                    tamanho++;
                    Console.WriteLine($"chave '{chave}' inserida no índice {indice} (tentativas: {tentativa + 1})");
                    return;
                }

               
                if (tabela[indice].chave == chave)
                {
                    tabela[indice] = (chave, valor);
                    Console.WriteLine($"chave '{chave}' atualizada no índice {indice}");
                    return;
                }

                tentativa++;
            } while (tentativa < capacidade);

            Console.WriteLine("não foi possível encontrar espaço para inserir");
        }

        public string Buscar(string chave)
        {
            int tentativa = 0;
            int indice;

            do
            {
                indice = DoubleHash(chave, tentativa);

               
                if (tabela[indice].chave == null)
                {
                    break;
                }

               
                if (tabela[indice].chave == chave && tabela[indice].chave != REMOVIDO)
                {
                    Console.WriteLine($"chave '{chave}' encontrada no índice {indice} (tentativas: {tentativa + 1})");
                    return tabela[indice].valor;
                }

                tentativa++;
            } while (tentativa < capacidade);

            Console.WriteLine($"chave '{chave}' não encontrada");
            return null;
        }

        public bool Remover(string chave)
        {
            int tentativa = 0;
            int indice;

            do
            {
                indice = DoubleHash(chave, tentativa);

                
                if (tabela[indice].chave == null)
                {
                    break;
                }

                
                if (tabela[indice].chave == chave && tabela[indice].chave != REMOVIDO)
                {
                    tabela[indice] = (REMOVIDO, null);
                    tamanho--;
                    Console.WriteLine($"chave '{chave}' removida do índice {indice}");
                    return true;
                }

                tentativa++;
            } while (tentativa < capacidade);

            Console.WriteLine($"chave '{chave}' não encontrada para remover");
            return false;
        }

        public void MostrarTabela()
        {
            Console.WriteLine("\n--- tabela hash com double hashing ---");
            Console.WriteLine($"capacidade: {capacidade} | itens: {tamanho}");
            Console.WriteLine($"fator de carga: {(double)tamanho / capacidade:F2}");

            for (int i = 0; i < capacidade; i++)
            {
                Console.Write($"índice {i,2}: ");

                if (tabela[i].chave == null)
                {
                    Console.WriteLine("[ vazio ]");
                }
                else if (tabela[i].chave == REMOVIDO)
                {
                    Console.WriteLine("[ removido ]");
                }
                else
                {
                    Console.WriteLine($"[{tabela[i].chave} -> {tabela[i].valor}]");
                }
            }
        }

        public void MostrarEstatisticas()
        {
            int posicoesVazias = 0;
            int posicoesRemovidas = 0;
            int colisoes = 0;

            for (int i = 0; i < capacidade; i++)
            {
                if (tabela[i].chave == null)
                    posicoesVazias++;
                else if (tabela[i].chave == REMOVIDO)
                    posicoesRemovidas++;
            }

            
            for (int i = 0; i < capacidade; i++)
            {
                if (tabela[i].chave != null && tabela[i].chave != REMOVIDO)
                {
                    int indiceOriginal = Hash1(tabela[i].chave);
                    if (indiceOriginal != i)
                    {
                        colisoes++;
                    }
                }
            }

            Console.WriteLine("\n--- estatisticas ---");
            Console.WriteLine($"posições vazias: {posicoesVazias}");
            Console.WriteLine($"posições removidas: {posicoesRemovidas}");
            Console.WriteLine($"colisões: {colisoes}");
            Console.WriteLine($"eficiência: {((double)(capacidade - posicoesVazias - posicoesRemovidas) / capacidade):F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("tabela hash com double hashing");
            Console.WriteLine("usando duas funções hash para resolver colisões");

            TabelaHashDoubleHash tabela = new TabelaHashDoubleHash(11); 
            bool rodando = true;

            
            tabela.Inserir("joao", "desenvolvedor");
            tabela.Inserir("maria", "designer");
            tabela.Inserir("pedro", "gerente");
            tabela.Inserir("ana", "analista");
            tabela.Inserir("carlos", "testador");

            while (rodando)
            {
                tabela.MostrarTabela();
                tabela.MostrarEstatisticas();

                Console.WriteLine("\n--- menu ---");
                Console.WriteLine("1 - inserir");
                Console.WriteLine("2 - buscar");
                Console.WriteLine("3 - remover");
                Console.WriteLine("4 - sair");
                Console.Write("opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Console.Write("chave: ");
                        string chaveInserir = Console.ReadLine();
                        Console.Write("valor: ");
                        string valorInserir = Console.ReadLine();
                        tabela.Inserir(chaveInserir, valorInserir);
                        break;

                    case "2":
                        Console.Write("chave para buscar: ");
                        string chaveBuscar = Console.ReadLine();
                        var resultado = tabela.Buscar(chaveBuscar);
                        if (resultado != null)
                        {
                            Console.WriteLine($"valor: {resultado}");
                        }
                        break;

                    case "3":
                        Console.Write("chave para remover: ");
                        string chaveRemover = Console.ReadLine();
                        tabela.Remover(chaveRemover);
                        break;

                    case "4":
                        rodando = false;
                        Console.WriteLine("saindo...");
                        break;

                    default:
                        Console.WriteLine("opção inválida!");
                        break;
                }

                if (rodando)
                {
                    Console.WriteLine("\nenter para continuar...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }
    }
}
