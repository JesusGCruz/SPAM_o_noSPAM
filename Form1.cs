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
            string result = FormulaBayes.check(txtMessage.Text);
            showResult(result);
            txtMessage.Clear();
            txtMessage.Focus();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
