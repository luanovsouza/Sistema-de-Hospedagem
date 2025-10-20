using SistemaDeHospedagem.Models;

namespace SistemaDeHospedagem.Services;

public class ReservaService
{
    public List<Pessoa> Hospedes = new List<Pessoa>();
    public Suite Suite { get; set; }
    public int DiasReservados { get; set; }

    public ReservaService(Suite suite, int diasReservados)
    {
        Suite = suite;
        DiasReservados = diasReservados;
    }
    
    
}