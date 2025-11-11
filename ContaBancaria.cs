class ContaBancaria 
{
    public ContaBancaria(int numerodaconta, decimal saldo)
    {
        NumeroDaConta = numerodaconta;
        Saldo = saldo;
    }

    public int NumeroDaConta { get; set; }
    public decimal Saldo { get; set; }


    public void Depositar(decimal valor)
    {
        Saldo += valor;
    }
}