using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioClase
{
    public partial class Form1 : Form
    {
        int caso = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Image = EjercicioClase.Properties.Resources.semaforo;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            switch (caso)
            {
                case 0:
                    pictureBox1.Image = EjercicioClase.Properties.Resources.semaforo;
                    timer1.Interval = 5000;
                    caso = 1;
                    break;

                case 1:
                    pictureBox1.Image = EjercicioClase.Properties.Resources.semaforo2;
                    timer1.Interval = 2000;
                    caso = 2;
                    break;

                case 2:
                    pictureBox1.Image = EjercicioClase.Properties.Resources.semaforo3;
                    timer1.Interval = 5000;
                    caso = 0;
                    break;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = EjercicioClase.Properties.Resources.semaforo;
        }
    }
}
