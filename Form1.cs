namespace SPAMnoSPAM
{
    public partial class Form1 : Form
    {
        private List<string> spams = new List<string> {
            // Finanzas
            "gratis",
            "gana dinero",
            "ingresos rapidos",
            "oferta limitada",
            "dinero extra",
            "sin inversion",
            "credito facil",
            "prestamo inmediato",
            // Urgencias
            "urgente",
            "actua ahora",
            "ultimo aviso",
            "tiempo limitado",
            "no pierdas esta oportunidad",
            // Promosiones
            "100% gratis",
            "premio",
            "has ganado",
            "felicidades",
            "oferta exclusiva",
            "descuento increible",
            // Sospechosas
            "haz clic aqui",
            "verifica tu cuenta",
            "confirmacion requerida",
            "acceso inmediato",
            "seguridad comprometida",
            // Productos
            "viagra",
            "farmacia online",
            "perder peso rapido",
            "suplemento milagro",
            // Contenido adulto
            "xxx",
            "adulto",
            "citas calientes",
            "contenido exclusivo"
        };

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
            //System.Diagnostics.Debug.WriteLine(message);
            string[] palabras = message.Trim().ToLower().Split(" ");
            bool test = false;
            foreach (string palabra in palabras) { 
                if(spams.Contains(palabra))
                    test = true;
            }
            showResult(test.ToString());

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
