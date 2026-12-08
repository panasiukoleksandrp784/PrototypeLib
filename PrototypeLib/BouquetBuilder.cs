using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeLib
{
    public abstract class BouquetBuilder
    {
        protected Bouquet bouquet = new Bouquet();

        public abstract void Reset();
        public abstract void AddMainFlowers();
        public abstract void AddGreenery();
        public abstract void AddWrapping();
        public abstract void AddRibbon();
        public abstract void AddDecoration();
        public abstract void AddCard();
        public abstract Bouquet GetBouquet();
    }
}
