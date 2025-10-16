using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace domaci_2
{
    public class FORMAKALKULATOR : Form
    {
        Button Plus = new Button();
        Button Minus = new Button();
        Button Puta = new Button();
        Button Podeljeno = new Button();
        TextBox PrviBroj = new TextBox();
        TextBox DrugiBroj = new TextBox();
        Label Rezultat = new Label();

        public FORMAKALKULATOR()
        {
            this.Text = "Kalkulator";
            this.Size = new Size(400, 400);
            PrviBroj.Location = new Point(50, 50);
            PrviBroj.Width = 100;
            DrugiBroj.Location = new Point(200, 50);
            DrugiBroj.Width = 100;
            Plus.Text = "+";
            Plus.Location = new Point(50, 100);
            Minus.Text = "-";
            Minus.Location = new Point(150, 100);
            Puta.Text = "*";
            Puta.Location = new Point(250, 100);
            Podeljeno.Text = "/";
            Podeljeno.Location = new Point(350, 100);
            Rezultat.Text = "Rezultat:";
            Rezultat.Location = new Point(50, 150);
            Rezultat.Width = 300;
            this.Controls.Add(PrviBroj);
            this.Controls.Add(DrugiBroj);
            this.Controls.Add(Plus);
            this.Controls.Add(Minus);
            this.Controls.Add(Puta);
            this.Controls.Add(Podeljeno);
            this.Controls.Add(Rezultat);
            Plus.Click += Plus_Click;
            Minus.Click += Minus_Click;
            Puta.Click += Puta_Click;
            Podeljeno.Click += Podeljeno_Click;





        }
        private void Plus_Click(object sender, EventArgs e)
        {

            {
                double broj1 = Convert.ToDouble(PrviBroj.Text);
                double broj2 = Convert.ToDouble(DrugiBroj.Text);
                double rezultat = broj1 + broj2;
                Rezultat.Text = "Rezultat: " + rezultat.ToString();
            }


        }

        private void Minus_Click(object sender, EventArgs e)
        {

            {
                double broj1 = Convert.ToDouble(PrviBroj.Text);
                double broj2 = Convert.ToDouble(DrugiBroj.Text);
                double rezultat = broj1 - broj2;
                Rezultat.Text = "Rezultat: " + rezultat.ToString();
            }

            {

            }
        }
        private void Puta_Click(object sender, EventArgs e)
        {

            {
                double broj1 = Convert.ToDouble(PrviBroj.Text);
                double broj2 = Convert.ToDouble(DrugiBroj.Text);
                double rezultat = broj1 * broj2;
                Rezultat.Text = "Rezultat: " + rezultat.ToString();
            }

            {

            }
        }
        private void Podeljeno_Click(object sender, EventArgs e)
        {

            {
                double broj1 = Convert.ToDouble(PrviBroj.Text);
                double broj2 = Convert.ToDouble(DrugiBroj.Text);
                Rezultat.Text = "Rezultat: " + Rezultat.ToString();
            }
        }
    }
}


            
            

            










