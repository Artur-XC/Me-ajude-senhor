namespace Me_ajude_senhor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private string ClassificarIMC(double imc)
        {
            if (imc < 18.5)
                return "Abaixo do peso";
            else if (imc < 25)
                return "Peso normal";
            else if (imc < 30)
                return "Sobrepeso";
            else if (imc < 35)
                return "Obesidade grau 1";
            else if (imc < 40)
                return "Obesidade grau 2";
            else
                return "Obesidade grau 3";
        }

        private void BT_calcular_Click(object sender, EventArgs e)
        {
            double altura, peso, imc;

            altura = (double)Num_Altura.Value;
            peso = (double)Num_Peso.Value;

            imc = peso / Math.Pow(altura, 2);

            string classe = ClassificarIMC(imc);

            lbl_IMC.Text = $"IMC: {imc:F2} kg/m² - {classe}";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MessageBox.Show("Bem-Vindo á calculadora de IMC");
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show("Deseja mesmo fechar?",
                             "Calculadora de IMC",
                             MessageBoxButtons.YesNo);
            if (r == DialogResult.No)
                e.Cancel = true;
        }
    }
}
