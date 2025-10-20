using SistemaDeHospedagem.Models;

namespace SistemaDeHospedagem.Services;

public class ReservaService
{
    public List<Pessoa> Hospedes = new List<Pessoa>();
    public Suite Suite { get; set; }
    public int DiasReservados { get; set; }

    public ReservaService(int diasReservados, Suite suite)
    {
        DiasReservados = diasReservados;
        Suite = suite;
    }

    public void CadastrarHospede(List<Pessoa> hospedes)
    {
        Hospedes = hospedes;
    }

    public void CadastrarSuite(Suite suite)
    {
        if (Hospedes.Count > Suite.Capacidade)
        {
            throw new Exception("A quantidade de hospedes é maior que a Capacidade da suíte");
        }
        Suite = suite;
    }

    public int ObterQuantidadeHospedes()
    {
        return Hospedes.Count;
    }

    public double CalcularValorDiaria()
    {
        double desconto = 0.10;
        double valor = DiasReservados * Suite.ValorDiaria;
        
        if (DiasReservados >= 10)
        {
            return (DiasReservados * Suite.ValorDiaria) * desconto;
        }

        return valor;
    }
}