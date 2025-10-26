using Microsoft.VisualBasic;
using System.Windows.Forms;

namespace ContadorCrescenteDecrescente
{
    public partial class frmContadorCrescenteDecrescente : Form
    {
        int numeroPrimeiro = 0;
        int numeroFinal = 0;

        public frmContadorCrescenteDecrescente()
        {
            InitializeComponent();
            txtNumeroInicial.KeyPress += SomenteNumeros_KeyPress;
            txtNumeroFinal.KeyPress += SomenteNumeros_KeyPress;
        }

        private void SomenteNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnRealizarContagem_Click(object sender, EventArgs e)
        {
            listContagem.Items.Clear();

            if (int.TryParse(txtNumeroInicial.Text, out numeroPrimeiro) && int.TryParse(txtNumeroFinal.Text, out numeroFinal))
            {

                if (numeroPrimeiro > numeroFinal)
                {
                    for (int i = numeroPrimeiro; i >= numeroFinal; i--)
                    {
                        listContagem.Items.Add(i);

                    }
                }
                else
                {
                    for (int i = numeroPrimeiro; i <= numeroFinal; i++)
                    {
                        listContagem.Items.Add(i);

                    }
                }
            }
            else
            {
                MessageBox.Show("Digite apenas Números nos Campos de Números!", "Erro de Conversão", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLimparForm_Click(object sender, EventArgs e)
        {
            txtNumeroInicial.Clear();
            txtNumeroFinal.Clear();
            listContagem.Items.Clear();
        }
    }
}
