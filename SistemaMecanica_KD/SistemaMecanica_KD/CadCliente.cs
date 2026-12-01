using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaMecanica_KD
{
    public partial class CadCliente : Form
    {
        public CadCliente()
        {
            InitializeComponent();
        }

        private void CadCliente_Load(object sender, EventArgs e)
        {

        }

        private void btn_cad_cli_Click(object sender, EventArgs e)
        {

            //Validação do campo nome
            if (string.IsNullOrEmpty(txt_nome_cliente.Text))
            {
                MessageBox.Show("O campo Nome é obrigatório!","Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_nome_cliente.Focus();
                return;
            }

            //Validação do campo Telefone 
            if (string.IsNullOrEmpty(txt_telefone.Text))
            {
                MessageBox.Show("O campo Telefone é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_telefone.Focus();
                return;
            }

            //Validação do campo E-mail
            if (string.IsNullOrEmpty(txt_email.Text))
            {
                MessageBox.Show("O campo E-mail é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_email.Focus();
                return;
            }

            //Validação do campo Endereço
            if (string.IsNullOrEmpty(txt_endereco.Text))
            {
                MessageBox.Show("O campo Endereço é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_endereco.Focus();
                return;
            }

            //Validação do campo CEP
            if (string.IsNullOrEmpty(txt_cep.Text))
            {
                MessageBox.Show("O campo CEP é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_cep.Focus();
                return;
            }

            //Validação do campo Rua/Avenida
            if (string.IsNullOrEmpty(txt_rua.Text))
            {
                MessageBox.Show("O campo Rua / Avenida é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_rua.Focus();
                return;
            }

            //Validação do campo Número
            if (string.IsNullOrEmpty(txt_numero.Text))
            {
                MessageBox.Show("O campo Número é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_numero.Focus();
                return;
            }

            //Validação do campo Bairro
            if (string.IsNullOrEmpty(txt_bairro.Text))
            {
                MessageBox.Show("O campo Bairro é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_bairro.Focus();
                return;
            }

            //Validação do campo Cidade
            if (string.IsNullOrEmpty(txt_email.Text))
            {
                MessageBox.Show("O campo Cidade é obrigatório!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_cidade.Focus();
                return;
            }

            //Validação da seleção de gênero
            if (!rb_masculino.Checked && !rb_feminino.Checked && !rb_outro.Checked)
            {
                MessageBox.Show("Selecione uma opção de gênero", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //Validação de Seleção de Estado
            if (cb_estado.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cb_estado.Text))
            {
                MessageBox.Show("Selecione um Estado", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //Validação de Seleção de País
            if (cb_pais.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cb_pais.Text))
            {
                MessageBox.Show("Selecione um País", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
