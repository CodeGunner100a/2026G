using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXASB225
{
    public partial class Form1 : Form
    {
        Vector v1, v2, v3, v4;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            v1 = new Vector();
            v2 = new Vector();
            v3 = new Vector();
            v4 = new Vector();

            

        }

        private void cargarRndToolStripMenuItem_Click(object sender, EventArgs e)
        {
            v1.CargarRnd(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            textBox4.Text = v1.Descargar();
        }

        private void descargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox5.Text = v1.Descargar();
        }

        private void cargarRndToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            v2.CargarRnd(int.Parse(textBox1.Text), int.Parse(textBox2.Text), int.Parse(textBox3.Text));
            textBox4.Text = v2.Descargar();
        }



        private void descargarToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            textBox6.Text = v2.Descargar();
        }


        private void descargarToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            textBox7.Text = v3.Descargar();
        }





        private void pregunta1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //1
            v1.Ejercicio1(v2, ref v3);

        }

        private void pregunta2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //2
            int a = int.Parse(textBox2.Text);
            int b = int.Parse(textBox3.Text);

            v1.IntercalarImparesPares(a, b);

            textBox5.Text = v1.Descargar();


        }
    }
}
