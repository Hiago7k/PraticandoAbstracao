class Filme 
{

    public Filme(string titulo, int classificatoriaetaria)
    {
        Titulo = titulo;
        ClassificatoriaEtaria = classificatoriaetaria;
    }


    public string Titulo { get; set; }
    public int ClassificatoriaEtaria { get; set; }

    public void ExibirResultado(int idadeUsuario)
    {
        if (idadeUsuario >= ClassificatoriaEtaria)
        {
            Console.WriteLine($"Usuario com essa idade pode assitir o flme");
        }
        else
        {
            Console.WriteLine($"Usuario com essa  idade nao pode assitir o flme");
        }
    }
}