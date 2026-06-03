namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;

public class MonitorMemoria : RotinaBase
{
    public MonitorMemoria() : base("Monitor de Memória")
    {
    }
    
    public override void Executar()
    {
        try
        {
            MostrarCabecalho();
            
            Random r = new Random();
            int uso = r.Next(20, 95);
            
            Console.WriteLine("Uso de memória: " + uso + "%");
            
            // Barra visual simples
            Console.Write("[");
            for (int i = 0; i < uso / 2; i++)
            {
                Console.Write("#");
            }
            for (int i = 0; i < 50 - (uso / 2); i++)
            {
                Console.Write(".");
            }
            Console.WriteLine("]");
            
            if (uso > 80)
            {
                Console.WriteLine("ALERTA! Memória muito alta!");
                AdicionarLog("ALERTA: Memória em " + uso + "%");
            }
            else
            {
                Console.WriteLine("Sistema estável");
            }
            
            ContarExecucao();
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro no monitor: " + erro.Message);
        }
    }
}