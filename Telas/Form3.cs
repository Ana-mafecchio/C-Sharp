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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnTabuada_Click(object sender, EventArgs e)
        {
            int numero;

            numero = Convert.ToInt32(txtNumero.Text);

            listBox1.Items.Clear();

            for (int i = 1; i <= 10; i++)
            {
                listBox1.Items.Add(numero + " x " + i + " = " + (numero * i));
            }
        }
    }
}
