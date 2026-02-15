namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = Convert.ToDouble(textBox1.Text);
                double num2 = Convert.ToDouble(textBox2.Text);

                double suma = num1 + num2;

				txtNumero1.Text = "Resultado: " + suma.ToString();
			}
            catch
            {
                MessageBox.Show("Por favor ingrese números válidos.");
            }
        }

        private void txtNumero1_Click(object sender, EventArgs e)
        {

        }
    }
}

