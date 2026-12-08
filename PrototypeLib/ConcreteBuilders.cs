using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeLib
{
    public class RomanticBouquetBuilder : BouquetBuilder
    {
        public override void Reset() { bouquet = new Bouquet(); }
        public override void AddMainFlowers() { bouquet.MainFlowers = "25 червоних троянд"; }
        public override void AddGreenery() { bouquet.Greenery = "евкаліпт і рускус"; }
        public override void AddWrapping() { bouquet.Wrapping = "матовий папір бордового кольору"; }
        public override void AddRibbon() { bouquet.Ribbon = "атласна стрічка"; }
        public override void AddDecoration() { bouquet.Decoration = "декоративні намистини"; }
        public override void AddCard() { bouquet.Card = "листівка «Люблю тебе»"; }
        public override Bouquet GetBouquet() { return bouquet; }
    }

    public class WeddingBouquetBuilder : BouquetBuilder
    {
        public override void Reset() { bouquet = new Bouquet(); }
        public override void AddMainFlowers() { bouquet.MainFlowers = "білі півонії та троянди"; }
        public override void AddGreenery() { bouquet.Greenery = "гіпсофіла та плющ"; }
        public override void AddWrapping() { bouquet.Wrapping = "білий шовк"; }
        public override void AddRibbon() { bouquet.Ribbon = "перлова стрічка"; }
        public override void AddDecoration() { bouquet.Decoration = "шпильки з перлинами"; }
        public override void AddCard() { bouquet.Card = "листівка «З днем весілля!»"; }
        public override Bouquet GetBouquet() { return bouquet; }
    }

    public class SpringBouquetBuilder : BouquetBuilder
    {
        public override void Reset() { bouquet = new Bouquet(); }
        public override void AddMainFlowers() { bouquet.MainFlowers = "тюльпани та нарциси"; }
        public override void AddGreenery() { bouquet.Greenery = "зелені гілочки"; }
        public override void AddWrapping() { bouquet.Wrapping = "крафтовий папір"; }
        public override void AddRibbon() { bouquet.Ribbon = "джутовий шнур"; }
        public override void AddDecoration() { bouquet.Decoration = "дерев’яні метелики"; }
        public override void AddCard() { bouquet.Card = "листівка «З весною!»"; }
        public override Bouquet GetBouquet() { return bouquet; }
    }
}
