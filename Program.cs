using System;
using System.Collections.Generic;
using aula_47___02.___AtividadeAvaliativa.models;
using aula_47___02.___AtividadeAvaliativa.models.Rotinas;

class Program
{
    // Lista polimórfica (guarda qualquer tipo de rotina)
    static List<IRotina> listaRotinas = new List<IRotina>();
    
    static void Main()
    {
        // Criar as rotinas
        listaRotinas.Add(new LimpezaTemp());
        listaRotinas.Add(new MonitorMemoria());
        listaRotinas.Add(new BackupRotina());
        listaRotinas.Add(new OrganizadorArquivos());
        listaRotinas.Add(new DiagnosticoSistema());
        
        int opcao;
        
        do
        {
            Console.Clear();
            Console.WriteLine("==========================================");
            Console.WriteLine("   SISTEMA DE ROTINA INTELIGENTE");
            Console.WriteLine("==========================================");
            Console.WriteLine("1 - Executar Limpeza");
            Console.WriteLine("2 - Monitorar Memória");
            Console.WriteLine("3 - Fazer Backup");
            Console.WriteLine("4 - Organizar Arquivos");
            Console.WriteLine("5 - Diagnóstico do Sistema");
            Console.WriteLine("6 - Executar TODAS as rotinas");
            Console.WriteLine("7 - Mostrar Logs");
            Console.WriteLine("0 - Sair");
            Console.WriteLine("==========================================");
            Console.Write("Opção: ");
            
            opcao = int.Parse(Console.ReadLine());
            
            switch (opcao)
            {
                case 1:
                    ExecutarRotina<LimpezaTemp>();
                    break;
                case 2:
                    ExecutarRotina<MonitorMemoria>();
                    break;
                case 3:
                    ExecutarRotina<BackupRotina>();
                    break;
                case 4:
                    ExecutarRotina<OrganizadorArquivos>();
                    break;
                case 5:
                    ExecutarRotina<DiagnosticoSistema>();
                    break;
                case 6:
                    ExecutarTodas();
                    break;
                case 7:
                    MostrarLogs();
                    break;
                case 0:
                    Console.WriteLine("Saindo... Até logo!");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }
            
            if (opcao != 0)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
            
        } while (opcao != 0);
    }
    
    // Método genérico para executar uma rotina específica
    static void ExecutarRotina<T>() where T : IRotina, new()
    {
        T rotina = new T();
        rotina.Executar();
    }
    
    // Executa todas as rotinas (POLIMORFISMO)
    static void ExecutarTodas()
    {
        Console.WriteLine("EXECUTANDO TODAS AS ROTINAS");
        Console.WriteLine("==========================================");
        
        foreach (IRotina rotina in listaRotinas)
        {
            Console.WriteLine("\nIniciando: " + rotina.ObterDescricao());
            rotina.Executar();
            Console.WriteLine("-----------------------");
        }
        
        Console.WriteLine("\nTODAS AS ROTINAS FORAM EXECUTADAS!");
    }
    
    // Mostrar logs salvos
    static void MostrarLogs()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("LOGS DO SISTEMA");
        Console.WriteLine("==========================================");
        
        if (System.IO.File.Exists("logs.txt"))
        {
            string conteudo = System.IO.File.ReadAllText("logs.txt");
            Console.WriteLine(conteudo);
        }
        else
        {
            Console.WriteLine("Nenhum log encontrado ainda.");
        }
    }
}