namespace aula_47___02.___AtividadeAvaliativa.models.Rotinas;

public class OrganizadorArquivos : RotinaBase
{
    public OrganizadorArquivos() : base("Organizador de Arquivos")
    {
    }
    
    public override void Executar()
    {
        try
        {
            MostrarCabecalho();
            
            Random r = new Random();
            
            int imagens = r.Next(10, 50);
            int videos = r.Next(5, 20);
            int documentos = r.Next(15, 40);
            int outros = r.Next(5, 15);
            
            Console.WriteLine("ORGANIZANDO ARQUIVOS:");
            Console.WriteLine("Imagens encontradas: " + imagens);
            Console.WriteLine("Vídeos encontrados: " + videos);
            Console.WriteLine("Documentos encontrados: " + documentos);
            Console.WriteLine("Outros arquivos: " + outros);
            Console.WriteLine("-----------------------");
            Console.WriteLine("Total organizado: " + (imagens + videos + documentos + outros));
            
            ContarExecucao();
        }
        catch (Exception erro)
        {
            Console.WriteLine("Erro na organização: " + erro.Message);
        }
    }
}