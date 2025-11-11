class Funcionario 
{
    public string Nome { get; set; }
    public string Cargo { get; set; }

    public Funcionario(string nome, string cargo)
    {
        Nome = nome;
        Cargo = cargo;
    }


    public void  Promover(string NovoCargo)
    {

       string AtualCargo = NovoCargo = Cargo;

        if (NovoCargo == Cargo)
        {
            Console.WriteLine("Nao e possivel promover para o mesmo cargo");
        }
        else 
        {
            Console.WriteLine(AtualCargo);
        }

            

    }


}