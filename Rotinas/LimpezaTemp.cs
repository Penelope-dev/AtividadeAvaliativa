namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;

public class LimpezaTemp : RotinaBase
{
    public LimpezaTemp() : base("Limpeza de Arquivos Temporarios")
    {
    }
    
    public override void Executar()
    {
        try
        {
            MostrarCabecalho();
            
            Random r = new Random();
            int arquivos = r.Next(50, 200);
            
            Console.WriteLine("Limpando arquivos temporarios...");
            Console.WriteLine("Arquivos removidos: " + arquivos);
            Console.WriteLine("Espaço liberado: " + (arquivos * 0.5) + " MB");
            
            ContarExecucao();
            Console.WriteLine("LIMPEZA CONCLUÍDA!");
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro na limpeza: " + erro.Message);
        }
    }
}