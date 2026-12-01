namespace DS_Projeto
{
    public partial class frmTelaInicial : Form
    {
        public frmTelaInicial()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {

            //Aviso para o campo Nome
            if (String.IsNullOrWhiteSpace(txt_nome.Text))
            {
                MessageBox.Show("Preencha o campo Nome!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_nome.Focus();
            }
            
            //Aviso para o campo Senha
            else if (String.IsNullOrWhiteSpace(txt_senha.Text))
            {
                MessageBox.Show("Preencha o campo Senha!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_senha.Focus();
            }

            else if (txt_nome.Text == "Kaik" && txt_senha.Text == "1234")
            {
                frmMenu menu = new frmMenu();
                menu.lbl_bemvindo.Text = "Bem-vindo, " + txt_nome.Text + "!";
                menu.Show();
                this.Hide();
            }

            else
            {
                MessageBox.Show("Nome ou Senha incorretos", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    } 
}
