namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;

public class DiagnosticoSistema : RotinaBase
{
    public DiagnosticoSistema() : base("Diagnóstico do Sistema")
    {
    }
    
    public override void Executar()
    {
        try
        {
            MostrarCabecalho();
            
            Console.WriteLine("Informações do Sistema:");
            Console.WriteLine("Computador: " + Environment.MachineName);
            Console.WriteLine("Usuário: " + Environment.UserName);
            Console.WriteLine("Sistema Operacional: " + Environment.OSVersion);
            Console.WriteLine("Data/Hora: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
            Console.WriteLine("Processadores: " + Environment.ProcessorCount);
            
            ContarExecucao();
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro no diagnóstico: " + erro.Message);
        }
    }
}