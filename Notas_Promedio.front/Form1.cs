using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Notas_Promedio.front
{
    public partial class Form1 : Form
    {
        int nota1, nota2, nota3, nota4;
        double promedio;
        int cantnotas = 0;
        public Form1()
        {
            InitializeComponent();


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            nota1 = Convert.ToInt32(textBox1.Text);
            if (nota1 >= 7)
            {
                textBox1.BackColor = Color.Green;
            }
            if (nota1 < 4)
            {
                textBox1.BackColor = Color.Red;
            }
            if (nota1 >= 4 && nota1 < 7)
            {
                textBox1.BackColor = Color.Yellow;
            }

        }

        private void CALCPROM_Click(object sender, EventArgs e)
        {
            nota1 = Convert.ToInt32(textBox1.Text);
            nota2 = Convert.ToInt32(textBox2.Text);
            nota3 = Convert.ToInt32(textBox3.Text);
            nota4 = Convert.ToInt32(textBox4.Text);

            for (int i = 0; i <= cantnotas; i++)
            {
                if (nota1 >= 0 && nota1 <= 10)
                {
                    promedio = promedio + nota1;
                    cantnotas++;
                }
                if (nota2 >= 0 && nota2 <= 10)
                {
                    promedio = promedio + nota2;
                    cantnotas++;
                }
                if (nota3 >= 0 && nota3 <= 10)
                {
                    promedio = promedio + nota3;
                    cantnotas++;
                }
                if (nota4 >= 0 && nota4 <= 10)
                {
                    promedio = promedio + nota4;
                    cantnotas++;
                }
                else
                {
                    MessageBox.Show("Ingrese notas entre 0 y 10");
                }

                promedio = promedio / cantnotas;
                resultprom.Text = promedio.ToString();
                break;
            }




        }

        private void resultprom_Click(object sender, EventArgs e)
        {

        }

        private void NOTA4_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            nota2 = Convert.ToInt32(textBox2.Text);
            if (nota2 >= 7)
            {
                textBox2.BackColor = Color.Green;
            }
            if (nota2 < 4)
            {
                textBox2.BackColor = Color.Red;
            }
            if (nota2 >= 4 && nota3 < 7)
            {
                textBox2.BackColor = Color.Yellow;
            }

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            nota3 = Convert.ToInt32(textBox3.Text);
            if (nota3 >= 7)
            {
                textBox3.BackColor = Color.Green;
            }
            if (nota3 < 4)
            {
                textBox3.BackColor = Color.Red;
            }
            if (nota3 >= 4 && nota3 < 7)
            {
                textBox3.BackColor = Color.Yellow;
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            nota4 = Convert.ToInt32(textBox4.Text);
            if (nota4 >= 7)
            {
                textBox4.BackColor = Color.Green;
            }
            if (nota4 < 4)
            {
                textBox4.BackColor = Color.Red;
            }
            if (nota4 >= 4 && nota4 < 7)
            {
                textBox4.BackColor = Color.Yellow;
            }
        }
    }
}
