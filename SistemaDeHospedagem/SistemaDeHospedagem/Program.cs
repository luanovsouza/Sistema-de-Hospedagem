using SistemaDeHospedagem.Models;
using SistemaDeHospedagem.Services;

namespace SistemaDeHospedagem;

public class Program
{
    static void Main(string[] args)
    {
        try
        {
            List<Pessoa> hospedes = new List<Pessoa>();

            var pessoa1 = new Pessoa("Luis Gonzaga", "Felipe", "112.969.242-31");
            var pessoa2 = new Pessoa("Fernando Diniz", "Souza", "231.551.875-98");
            var pessoa3 = new Pessoa("Luis Henrique", "Oliveira", "773.886.989-12");
            
            hospedes.Add(pessoa1);
            hospedes.Add(pessoa2);
            hospedes.Add(pessoa3);

            var suite = new Suite("Básica", 3, 30);
        
            var reserva = new ReservaService(10, suite);
            reserva.CadastrarHospede(hospedes);
            reserva.CadastrarSuite(suite);

            Console.WriteLine($"Hóspedes: {reserva.ObterQuantidadeHospedes()}");
            Console.WriteLine($"Valor da diária: {reserva.CalcularValorDiaria()}");
        }
        catch (Exception e)
        {
            Console.Write("Um erro ocorreu: ");
            Console.Write(e.Message);
        }
        
    }
}