using System;
using System.Collections.Generic;
using SistemaCelulares.Models;

namespace SistemaCelulares
{
    class Program
    {
        static List<ICelular> celulares = new List<ICelular>();

        static void Main(string[] args)
        {
            Console.Title = "Sistema de Gerenciamento de Celulares";
            PreencherDadosExemplo();
            bool executando = true;

            while (executando)
            {
                Console.Clear();
                ExibirMenu();
                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarCelular();
                        break;
                    case "2":
                        ListarCelulares();
                        break;
                    case "3":
                        TestarCelular();
                        break;
                    case "4":
                        DemonstrarPolimorfismo();
                        break;
                    case "5":
                        executando = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        Pausar();
                        break;
                }
            }

            Console.WriteLine("Programa encerrado. Obrigado!");
        }

        static void PreencherDadosExemplo()
        {
            // Dados de exemplo para teste
            celulares.Add(new Iphone("13 Pro", "16.0", true));
            celulares.Add(new Samsung("S22 Ultra", "13", true));
            celulares.Add(new Xiaomi("Note 10", "13", true));
        }

        static void ExibirMenu()
        {
            Console.WriteLine("=== SISTEMA DE GERENCIAMENTO DE CELULARES ===");
            Console.WriteLine("1. 📱 Cadastrar novo celular");
            Console.WriteLine("2. 📋 Listar todos os celulares");
            Console.WriteLine("3. 🔧 Testar um celular");
            Console.WriteLine("4. 🔄 Demonstrar polimorfismo");
            Console.WriteLine("5. ❌ Sair");
            Console.Write("\nEscolha uma opção: ");
        }

        static void CadastrarCelular()
        {
            Console.Clear();
            Console.WriteLine("=== CADASTRAR NOVO CELULAR ===");
            Console.WriteLine("1. 🍎 iPhone");
            Console.WriteLine("2. 📱 Samsung");
            Console.WriteLine("3. ⚡ Xiaomi");
            Console.Write("Escolha a marca: ");
            
            string opcao = Console.ReadLine();
            string modelo, versao;

            switch (opcao)
            {
                case "1":
                    Console.Write("Modelo do iPhone (ex: 14 Pro Max): ");
                    modelo = Console.ReadLine();
                    Console.Write("Versão do iOS (ex: 16.1): ");
                    versao = Console.ReadLine();
                    Console.Write("Possui FaceID? (s/n): ");
                    bool faceID = Console.ReadLine().ToLower() == "s";
                    
                    celulares.Add(new Iphone(modelo, versao, faceID));
                    Console.WriteLine("\n✅ iPhone cadastrado com sucesso!");
                    break;

                case "2":
                    Console.Write("Modelo do Samsung (ex: S23 Ultra): ");
                    modelo = Console.ReadLine();
                    Console.Write("Versão do Android (ex: 13): ");
                    versao = Console.ReadLine();
                    Console.Write("Possui S-Pen? (s/n): ");
                    bool sPen = Console.ReadLine().ToLower() == "s";
                    
                    celulares.Add(new Samsung(modelo, versao, sPen));
                    Console.WriteLine("\n✅ Samsung cadastrado com sucesso!");
                    break;

                case "3":
                    Console.Write("Modelo do Xiaomi (ex: Redmi Note 12): ");
                    modelo = Console.ReadLine();
                    Console.Write("Versão do MIUI (ex: 14): ");
                    versao = Console.ReadLine();
                    Console.Write("Possui infravermelho? (s/n): ");
                    bool infravermelho = Console.ReadLine().ToLower() == "s";
                    
                    celulares.Add(new Xiaomi(modelo, versao, infravermelho));
                    Console.WriteLine("\n✅ Xiaomi cadastrado com sucesso!");
                    break;

                default:
                    Console.WriteLine("❌ Opção inválida!");
                    break;
            }

            Pausar();
        }

        static void ListarCelulares()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE CELULARES CADASTRADOS ===\n");
            
            if (celulares.Count == 0)
            {
                Console.WriteLine("📭 Nenhum celular cadastrado.");
            }
            else
            {
                for (int i = 0; i < celulares.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {celulares[i].Marca} {celulares[i].Modelo}");
                    Console.WriteLine($"   📊 {celulares[i].ObterEspecificacoes()}");
                    Console.WriteLine();
                }
            }

            Pausar();
        }

        static void TestarCelular()
        {
            Console.Clear();
            Console.WriteLine("=== TESTAR CELULAR ===\n");
            
            if (celulares.Count == 0)
            {
                Console.WriteLine("📭 Nenhum celular cadastrado para testar.");
                Pausar();
                return;
            }

            for (int i = 0; i < celulares.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {celulares[i].Marca} {celulares[i].Modelo}");
            }

            Console.Write("\nEscolha o número do celular para testar: ");
            
            if (int.TryParse(Console.ReadLine(), out int indice) && indice > 0 && indice <= celulares.Count)
            {
                ICelular celular = celulares[indice - 1];
                Console.Clear();
                Console.WriteLine($"=== TESTANDO {celular.Marca} {celular.Modelo} ===\n");

                celular.Ligar();
                Console.WriteLine();
                celular.FazerLigacao("(11) 99999-9999");
                Console.WriteLine();
                celular.EnviarMensagem("(11) 98888-7777", "Olá, teste de mensagem!");
                Console.WriteLine();
                celular.TirarFoto();

                // Testar métodos específicos
                Console.WriteLine("\n--- Métodos Específicos ---");
                if (celular is Iphone iphone)
                {
                    iphone.UsarSiri();
                }
                else if (celular is Samsung samsung)
                {
                    samsung.UsarBixby();
                }
                else if (celular is Xiaomi xiaomi)
                {
                    xiaomi.ControlarTV();
                }
            }
            else
            {
                Console.WriteLine("❌ Número inválido!");
            }

            Pausar();
        }

        static void DemonstrarPolimorfismo()
        {
            Console.Clear();
            Console.WriteLine("=== DEMONSTRAÇÃO DE POLIMORFISMO ===\n");
            
            if (celulares.Count == 0)
            {
                Console.WriteLine("📭 Nenhum celular cadastrado.");
                Pausar();
                return;
            }

            Console.WriteLine("🔁 Executando métodos polimórficos...\n");

            foreach (var celular in celulares)
            {
                Console.WriteLine($"--- {celular.Marca} {celular.Modelo} ---");
                Console.WriteLine($"📋 Especificações: {celular.ObterEspecificacoes()}");
                celular.Ligar();
                celular.FazerLigacao("(11) 97777-6666");
                Console.WriteLine();
            }

            Pausar();
        }

        static void Pausar()
        {
            Console.WriteLine("\n⏎ Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}