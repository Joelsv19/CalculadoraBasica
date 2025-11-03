using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        double primero;
        double segundo;
        string operador;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void AgregarNumero(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            txtPantalla.Text += boton.Text;
        }

        private void btn_cero_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "0";

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + "9";
        }

        private void btn_punto_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text + ".";
        }

        private void OperadorClick(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            operador = boton.Text;
            primero = double.Parse(txtPantalla.Text);
            txtPantalla.Clear();
        }

        private void btn_igual_Click(object sender, EventArgs e)
        {
            segundo = double.Parse(txtPantalla.Text);

            switch (operador)
            {
                case "+": txtPantalla.Text = (primero + segundo).ToString(); break;
                case "-": txtPantalla.Text = (primero - segundo).ToString(); break;
                case "*": txtPantalla.Text = (primero * segundo).ToString(); break;
                case "/":
                    if (segundo != 0)
                        txtPantalla.Text = (primero / segundo).ToString();
                    else
                        txtPantalla.Text = "Error";
                    break;
            }
        }

        private void btn_limpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Clear();
            primero = 0;
            segundo = 0;
            operador = "";
        }

        private void btn_raiz_Click(object sender, EventArgs e)
        {
            double numero;
            if (double.TryParse(txtPantalla.Text, out numero))
            {
                if (numero >= 0)
                    txtPantalla.Text = Math.Sqrt(numero).ToString();
                else
                    txtPantalla.Text = "Error";
            }
        }

        private void btn_sumar_Click(object sender, EventArgs e)
        {

            operador = "+";
            primero = double.Parse(txtPantalla.Text);
            txtPantalla.Clear();
        }

        private void btn_resta_Click(object sender, EventArgs e)
        {
            operador = "-";
            primero = double.Parse(txtPantalla.Text);
            txtPantalla.Clear();
        }

        private void btn_multiplicar_Click(object sender, EventArgs e)
        {
            operador = "*";
            primero = double.Parse(txtPantalla.Text);
            txtPantalla.Clear();
        }

        private void btn_division_Click(object sender, EventArgs e)
        {
            operador = "/";
            primero = double.Parse(txtPantalla.Text);
            txtPantalla.Clear();
        }
    }
    
}
