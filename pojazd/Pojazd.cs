using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pojazd
{
    public abstract class Pojazd
    {
        public abstract string Marka { get; set; }
        public abstract string Model { get; set; }
        private int _stanPaliwa;

        public abstract void UruchomSilnik();

        public virtual void Zatankuj(int ilość)
        {
            if (ilość <= 0)
            {
                Console.WriteLine($"Pojazd powinien mieć dodatnią ilość paliwa");
                return;
            }
            else
            {
                _stanPaliwa += ilość;
            }
            Console.WriteLine($"Aktualny stan paliwa {_stanPaliwa}");
        }

        public class Samochod : Pojazd
        {
            public override string Marka { get; set; }
            public override string Model { get; set; }
            public int liczba_drzwi;

            public override void UruchomSilnik()
            {
                Console.WriteLine($"Samochód {Marka} {Model} z {liczba_drzwi} drzwiami.");
            }
        }

        public class Motocykl : Pojazd
        {
            public override string Marka { get; set; }
            public override string Model { get; set; }
            public bool czySportowy { get; set; }
            public string _czySportowy;

            public override void UruchomSilnik()
            {
                if (czySportowy)
                {
                    _czySportowy = "Motocykl Sportowy";
                }
                else
                {
                    _czySportowy = "Motocykl zwykły";
                }
                Console.WriteLine($"Motocykl {Marka} {Model}. {_czySportowy}");
            }
        }
    }

}

