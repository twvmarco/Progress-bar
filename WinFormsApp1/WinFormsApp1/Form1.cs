namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int Contador = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (Contador < 100)
            {
                Contador++;
                txtcontador.Text = Convert.ToString(Contador);
                //progressBar1.Value=Contador;
                progressBar1.Increment(1);

            }
            else
            {
                timer1.Stop();
            }


        }

        private void btIniciar_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void btDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
