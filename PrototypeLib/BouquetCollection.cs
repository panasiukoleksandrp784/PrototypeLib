using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrototypeLib
{
    public class BouquetCollection
    {
        private List<Bouquet> items = new List<Bouquet>();
        public void AddCopies(Prototype prototype, int count)
        {
            for (int i = 0; i < count; i++)
                items.Add(prototype.Clone());
        }

        public List<Bouquet> GetAll()
        {
            return items;
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
