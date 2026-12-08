using PrototypeLib;

namespace PrototypeApp
{
    public partial class Form1 : Form
    {
        private Bouquet? prototype;
        private BouquetCollection collection = new BouquetCollection();
        public Form1()
        {
            InitializeComponent();
        }

        private void lstCopies_SelectedIndexChanged(object sender, EventArgs e)
        {
            int i = lstCopies.SelectedIndex;
            if (i < 0) return;

            txtCopy.Text = collection.GetAll()[i].Describe();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBuild_Click(object sender, EventArgs e)
        {
            BouquetBuilder builder;

            switch (cmbEvent.Text)
            {
                case "Романтичний": builder = new RomanticBouquetBuilder(); break;
                case "Весільний": builder = new WeddingBouquetBuilder(); break;
                default: builder = new SpringBouquetBuilder(); break;
            }

            FloristDirector director = new FloristDirector(builder);
            director.Construct();
            prototype = builder.GetBouquet();

            txtOriginal.Text = prototype.Describe();
            btnClone.Enabled = true;

            picBouquet.Image?.Dispose();
            picBouquet.Image = null;

            string path = Path.Combine(AppContext.BaseDirectory, "Images",
                                       builder.GetType().Name + ".png");
            if (File.Exists(path))
            {
                using (Bitmap tmp = new Bitmap(path))
                {
                    picBouquet.Image = new Bitmap(tmp);
                }
            }
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            if (prototype == null) return;

            int before = collection.GetAll().Count;
            collection.AddCopies(prototype, (int)numCopies.Value);

            List<Bouquet> all = collection.GetAll();
            for (int i = before; i < all.Count; i++)
            {
                lstCopies.Items.Add("Копія " + (i + 1) + ": " + all[i].MainFlowers);
            }
            lblCount.Text = "Копій: " + all.Count;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            collection.Clear();
            lstCopies.Items.Clear();
            txtCopy.Clear();
            lblCount.Text = "Копій: 0";
        }
    }
}
