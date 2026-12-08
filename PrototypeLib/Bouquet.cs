using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeLib
{
    public class Bouquet : Prototype
    {
        public string MainFlowers { get; set; } = "";
        public string Greenery { get; set; } = "";
        public string Wrapping { get; set; } = "";
        public string Ribbon { get; set; } = "";
        public string Decoration { get; set; } = "";
        public string Card { get; set; } = "";

        public string Describe()
        {
            return "Основні квіти: " + MainFlowers + Environment.NewLine +
                   "Зелень: " + Greenery + Environment.NewLine +
                   "Упаковка: " + Wrapping + Environment.NewLine +
                   "Стрічка: " + Ribbon + Environment.NewLine +
                   "Декор: " + Decoration + Environment.NewLine +
                   "Листівка: " + Card;
        }

        public Bouquet Clone()
        {
            return new Bouquet
            {
                MainFlowers = MainFlowers,
                Greenery = Greenery,
                Wrapping = Wrapping,
                Ribbon = Ribbon,
                Decoration = Decoration,
                Card = Card
            };
        }
    }
}
