namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;


public abstract class RotinaBase : IRotina
{
    // ATRIBUTOS (encapsulados - privados)
    private string nome;
    private DateTime dataCriacao;
    private List<string> logs;
    private int quantasVezesExecutou;
    
    // PROPRIEDADES PÚBLICAS
    public string Nome
    {
        get { return nome; }
        set { nome = value; }
    }
    
    public DateTime DataCriacao
    {
        get { return dataCriacao; }
        set { dataCriacao = value; }
    }
    
    public List<string> Logs
    {
        get { return logs; }
    }
    
    // CONSTRUTOR
    public RotinaBase(string nomeRotina)
    {
        nome = nomeRotina;
        dataCriacao = DateTime.Now;
        logs = new List<string>();
        quantasVezesExecutou = 0;
    }
    
    // MÉTODOS
    public void AdicionarLog(string mensagem)
    {
        string textoLog = DateTime.Now.ToString("HH:mm:ss") + " - " + mensagem;
        logs.Add(textoLog);
        
        // Salvar no arquivo
        File.AppendAllText("logs.txt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + nome + " - " + mensagem + "\n");
    }
    
    public void ContarExecucao()
    {
        quantasVezesExecutou++;
        AdicionarLog("Executada " + quantasVezesExecutou + " vezes");
    }
    
    public void MostrarCabecalho()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("ROTINA: " + nome);
        Console.WriteLine("Criada em: " + dataCriacao.ToString("dd/MM/yyyy"));
        Console.WriteLine("Executada: " + quantasVezesExecutou + " vezes");
        Console.WriteLine("==========================================");
    }
    
    // Método abstrato (cada filho vai implementar diferente)
    public abstract void Executar();
    
    // Método da interface
    public string ObterDescricao()
    {
        return nome + " - criada em " + dataCriacao.ToString("dd/MM/yyyy");
    }
}