namespace WinFormsApp1
{
    public partial class frmlogin : Form
    {
        public frmlogin()
        {
            InitializeComponent();
        }

        private void tlbconteudologin_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnentrar_Click(object sender, EventArgs e)
        {
            frmestoque estoque = new frmestoque();
            estoque.Show();
        }
    }
}
