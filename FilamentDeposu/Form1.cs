using FilamentDeposu.Data;

namespace FilamentDeposu
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new AppDbContext())
            {
                // Veritabaný yoksa oluþturur, varsa dokunmaz
                db.Database.EnsureCreated();
            }

            this.Text = "Bambu Lab Filament Takip - Veritabaný Hazýr";
        }
    }
}
