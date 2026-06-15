using System.Diagnostics;

namespace sisfatec
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void calculadoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("calc.exe");
        }

        private void canalYoutubeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string navegador = "\"C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe\"";
            string url = "https://youtu.be/DaJ0JAsJEAc?si=2I-aQ0ekMZnIDPl7";
            Process.Start(navegador, url);
        }
    }
}
