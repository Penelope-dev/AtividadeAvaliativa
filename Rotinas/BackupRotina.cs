namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;

public class BackupRotina : RotinaBase
{
    public BackupRotina() : base("Backup de Arquivos")
    {
    }
    
    public override void Executar()
    {
        try
        {
            MostrarCabecalho();
            
            Console.Write("Digite a pasta de origem: ");
            string origem = Console.ReadLine();
            
            Console.Write("Digite a pasta de destino: ");
            string destino = Console.ReadLine();
            
            if (origem == "" || destino == "")
            {
                Console.WriteLine("Pastas não podem ser vazias!");
                return;
            }
            
            Console.WriteLine("Fazendo backup de " + origem + " para " + destino);
            
            Random r = new Random();
            int arquivos = r.Next(10, 100);
            
            for (int i = 0; i < arquivos; i++)
            {
                if (i % 10 == 0)
                {
                    Console.Write(".");
                }
                System.Threading.Thread.Sleep(10);
            }
            
            Console.WriteLine();
            Console.WriteLine("Backup concluído!");
            Console.WriteLine(arquivos + " arquivos copiados");
            
            ContarExecucao();
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro no backup: " + erro.Message);
        }
    }
}