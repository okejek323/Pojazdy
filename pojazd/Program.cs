// See https://aka.ms/new-console-template for more information
using pojazd;
using static pojazd.Pojazd;

class Program
{
    static void Main(string[] args)
    {
        List<Pojazd> auta = new List<Pojazd>();
        Samochod auto1 = new Samochod
        {
            Marka = "Mazda",
            Model = "Miata",
            liczba_drzwi = 3
        };
        Motocykl motor1 = new Motocykl
        {
            Marka = "Suzuki",
            Model = "SGX",
            czySportowy = true
        };
        auta.Add(auto1);
        auta.Add(motor1);

        auto1.Zatankuj(13);
        motor1.Zatankuj(32);

        foreach (Pojazd p in auta)
        {
            p.UruchomSilnik();
        }
    }
}
