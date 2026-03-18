namespace SPAMnoSPAM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            formulaBayes(txtMessage.Text);
            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void formulaBayes(String message)
        {
            System.Diagnostics.Debug.WriteLine(message);
            lblResult.Visible = true;
            showResult("Mucha probabilidad de spam");
        }

        private void showResult(string result)
        {
            lblResult.Text = result;
            lblResult.Visible = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMessage.Clear();
            txtMessage.Focus();
            lblResult.Visible = false;
        }
    }
}
