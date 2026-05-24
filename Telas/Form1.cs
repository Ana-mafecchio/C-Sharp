using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Telas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tbUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string usuario = tbUsuario.Text;
            string senha = tbSenha.Text;

            if (usuario == "Ana" && senha == "1234")
            {
                MessageBox.Show("Bem-Vindo!");
            }
            else 
            {
                MessageBox.Show("Acesso Negado");
            }
            
        }

        private void btnSubtracao_Click(object sender, EventArgs e)
        {
            var n1 = Convert.ToInt32(tbNumero1.Text);
            var n2 = Convert.ToInt32(tbNumero2.Text);
            var resultado = n1 - n2;
            lbResultado.Text = resultado.ToString(); 
        }

        private void btnAdicao_Click(object sender, EventArgs e)
        {
            var n1 = Convert.ToInt32(tbNumero1.Text);
            var n2 = Convert.ToInt32(tbNumero2.Text);
            var resultado = n1 + n2;
            lbResultado.Text = resultado.ToString();

        }

        private void btnDivisao_Click(object sender, EventArgs e)
        {
            var n1 = Convert.ToInt32(tbNumero1.Text);
            var n2 = Convert.ToInt32(tbNumero2.Text);
            var resultado = n1 / n2;
            lbResultado.Text = resultado.ToString();
        }

        private void btnMultiplicacao_Click(object sender, EventArgs e)
        {
            var n1 = Convert.ToInt32(tbNumero1.Text);
            var n2 = Convert.ToInt32(tbNumero2.Text);
            var resultado = n1 * n2;
            lbResultado.Text = resultado.ToString();
        }
    }
}
