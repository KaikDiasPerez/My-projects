namespace SistemaMecanica_KD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            //&& = comparação entre os dois campos ao mesmo tempo
            if (txt_login.Text == "Kaik" && txt_senha.Text == "12345")
            {
                this.Hide();
                telainicial Form1 = new telainicial();
                Form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
