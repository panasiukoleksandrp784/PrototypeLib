using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeLib
{
    public class FloristDirector
    {
        private BouquetBuilder builder;

        public FloristDirector(BouquetBuilder builder)
        {
            this.builder = builder;
        }

        public void Construct()
        {
            builder.Reset();
            builder.AddMainFlowers();
            builder.AddGreenery();
            builder.AddWrapping();
            builder.AddRibbon();
            builder.AddDecoration();
            builder.AddCard();
        }
    }
}
