using System;
using System.Windows.Forms;

namespace TIMER
{
    public partial class Form1 : Form
    {
        // Va afuera para que el botón Iniciar y el Timer compartan el mismo número
        private int restante = 10;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            restante = 10; // Reinicia la cuenta
            lblTiempo.Text = restante.ToString();
            timer1.Start(); // Enciende el reloj
        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            timer1.Stop(); // Pausa el reloj
        }

        // Se ejecuta cada segundo (Interval = 1000)
        private void timer1_Tick(object sender, EventArgs e)
        {
            restante--;
            lblTiempo.Text = restante.ToString();

            if (restante == 0)
            {
                timer1.Stop(); // Evita que baje a negativos
                MessageBox.Show("¡Tiempo!");
            }
        }
    }
}
