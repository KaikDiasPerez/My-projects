namespace SistemaMecanica_KD
{
    partial class CadCliente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CadCliente));
            txt_codigo_cliente = new TextBox();
            txt_nome_cliente = new TextBox();
            lbl_codigo_cliente = new Label();
            txt_telefone = new TextBox();
            txt_email = new TextBox();
            lbl_nome_cliente = new Label();
            dtp_cliente = new DateTimePicker();
            lbl_data_de_nascimento = new Label();
            rb_masculino = new RadioButton();
            rb_feminino = new RadioButton();
            lbl_telefone = new Label();
            lbl_email = new Label();
            lbl_genero = new Label();
            txt_endereco = new TextBox();
            lbl_endereco = new Label();
            txt_cep = new TextBox();
            txt_rua = new TextBox();
            lbl_cep = new Label();
            lbl_rua = new Label();
            txt_numero = new TextBox();
            lbl_numero = new Label();
            txt_bairro = new TextBox();
            lbl_bairro = new Label();
            txt_cidade = new TextBox();
            lbl_cidade = new Label();
            lbl_estado = new Label();
            lbl_pais = new Label();
            btn_cad_cli = new Button();
            cb_estado = new ComboBox();
            btn_limpar_cli = new Button();
            btn_cancelar_cli = new Button();
            pictureBox1 = new PictureBox();
            cb_pais = new ComboBox();
            rb_outro = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_codigo_cliente
            // 
            txt_codigo_cliente.Location = new Point(41, 114);
            txt_codigo_cliente.Name = "txt_codigo_cliente";
            txt_codigo_cliente.ReadOnly = true;
            txt_codigo_cliente.Size = new Size(245, 23);
            txt_codigo_cliente.TabIndex = 0;
            // 
            // txt_nome_cliente
            // 
            txt_nome_cliente.Location = new Point(41, 159);
            txt_nome_cliente.Name = "txt_nome_cliente";
            txt_nome_cliente.Size = new Size(245, 23);
            txt_nome_cliente.TabIndex = 1;
            // 
            // lbl_codigo_cliente
            // 
            lbl_codigo_cliente.AutoSize = true;
            lbl_codigo_cliente.Location = new Point(41, 96);
            lbl_codigo_cliente.Name = "lbl_codigo_cliente";
            lbl_codigo_cliente.Size = new Size(46, 15);
            lbl_codigo_cliente.TabIndex = 3;
            lbl_codigo_cliente.Text = "Código";
            // 
            // txt_telefone
            // 
            txt_telefone.Location = new Point(41, 374);
            txt_telefone.Name = "txt_telefone";
            txt_telefone.PlaceholderText = "Número do Whatsapp";
            txt_telefone.Size = new Size(245, 23);
            txt_telefone.TabIndex = 4;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(41, 418);
            txt_email.Name = "txt_email";
            txt_email.PlaceholderText = "placeholder@gmail.com";
            txt_email.Size = new Size(245, 23);
            txt_email.TabIndex = 5;
            // 
            // lbl_nome_cliente
            // 
            lbl_nome_cliente.AutoSize = true;
            lbl_nome_cliente.Location = new Point(41, 141);
            lbl_nome_cliente.Name = "lbl_nome_cliente";
            lbl_nome_cliente.Size = new Size(40, 15);
            lbl_nome_cliente.TabIndex = 6;
            lbl_nome_cliente.Text = "Nome";
            // 
            // dtp_cliente
            // 
            dtp_cliente.Location = new Point(41, 217);
            dtp_cliente.MaxDate = new DateTime(2026, 12, 31, 0, 0, 0, 0);
            dtp_cliente.Name = "dtp_cliente";
            dtp_cliente.Size = new Size(245, 23);
            dtp_cliente.TabIndex = 7;
            // 
            // lbl_data_de_nascimento
            // 
            lbl_data_de_nascimento.AutoSize = true;
            lbl_data_de_nascimento.Location = new Point(41, 199);
            lbl_data_de_nascimento.Name = "lbl_data_de_nascimento";
            lbl_data_de_nascimento.Size = new Size(114, 15);
            lbl_data_de_nascimento.TabIndex = 8;
            lbl_data_de_nascimento.Text = "Data de Nascimento";
            // 
            // rb_masculino
            // 
            rb_masculino.AutoSize = true;
            rb_masculino.Location = new Point(41, 280);
            rb_masculino.Name = "rb_masculino";
            rb_masculino.Size = new Size(80, 19);
            rb_masculino.TabIndex = 9;
            rb_masculino.TabStop = true;
            rb_masculino.Text = "Masculino";
            rb_masculino.UseVisualStyleBackColor = true;
            // 
            // rb_feminino
            // 
            rb_feminino.AutoSize = true;
            rb_feminino.Location = new Point(41, 305);
            rb_feminino.Name = "rb_feminino";
            rb_feminino.Size = new Size(75, 19);
            rb_feminino.TabIndex = 10;
            rb_feminino.TabStop = true;
            rb_feminino.Text = "Feminino";
            rb_feminino.UseVisualStyleBackColor = true;
            // 
            // lbl_telefone
            // 
            lbl_telefone.AutoSize = true;
            lbl_telefone.Location = new Point(41, 356);
            lbl_telefone.Name = "lbl_telefone";
            lbl_telefone.Size = new Size(52, 15);
            lbl_telefone.TabIndex = 11;
            lbl_telefone.Text = "Telefone";
            // 
            // lbl_email
            // 
            lbl_email.AutoSize = true;
            lbl_email.Location = new Point(41, 400);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(41, 15);
            lbl_email.TabIndex = 12;
            lbl_email.Text = "E-mail";
            // 
            // lbl_genero
            // 
            lbl_genero.AutoSize = true;
            lbl_genero.Location = new Point(41, 253);
            lbl_genero.Name = "lbl_genero";
            lbl_genero.Size = new Size(45, 15);
            lbl_genero.TabIndex = 13;
            lbl_genero.Text = "Gênero";
            // 
            // txt_endereco
            // 
            txt_endereco.Location = new Point(357, 114);
            txt_endereco.Name = "txt_endereco";
            txt_endereco.Size = new Size(245, 23);
            txt_endereco.TabIndex = 14;
            // 
            // lbl_endereco
            // 
            lbl_endereco.AutoSize = true;
            lbl_endereco.Location = new Point(357, 96);
            lbl_endereco.Name = "lbl_endereco";
            lbl_endereco.Size = new Size(56, 15);
            lbl_endereco.TabIndex = 15;
            lbl_endereco.Text = "Endereço";
            // 
            // txt_cep
            // 
            txt_cep.Location = new Point(357, 159);
            txt_cep.Name = "txt_cep";
            txt_cep.Size = new Size(245, 23);
            txt_cep.TabIndex = 16;
            // 
            // txt_rua
            // 
            txt_rua.Location = new Point(357, 217);
            txt_rua.Name = "txt_rua";
            txt_rua.Size = new Size(245, 23);
            txt_rua.TabIndex = 17;
            // 
            // lbl_cep
            // 
            lbl_cep.AutoSize = true;
            lbl_cep.Location = new Point(357, 141);
            lbl_cep.Name = "lbl_cep";
            lbl_cep.Size = new Size(28, 15);
            lbl_cep.TabIndex = 18;
            lbl_cep.Text = "CEP";
            // 
            // lbl_rua
            // 
            lbl_rua.AutoSize = true;
            lbl_rua.Location = new Point(357, 199);
            lbl_rua.Name = "lbl_rua";
            lbl_rua.Size = new Size(84, 15);
            lbl_rua.TabIndex = 19;
            lbl_rua.Text = "Rua / Avenida ";
            // 
            // txt_numero
            // 
            txt_numero.Location = new Point(357, 276);
            txt_numero.Name = "txt_numero";
            txt_numero.Size = new Size(245, 23);
            txt_numero.TabIndex = 20;
            // 
            // lbl_numero
            // 
            lbl_numero.AutoSize = true;
            lbl_numero.Location = new Point(357, 258);
            lbl_numero.Name = "lbl_numero";
            lbl_numero.Size = new Size(51, 15);
            lbl_numero.TabIndex = 21;
            lbl_numero.Text = "Número";
            // 
            // txt_bairro
            // 
            txt_bairro.Location = new Point(357, 341);
            txt_bairro.Name = "txt_bairro";
            txt_bairro.Size = new Size(245, 23);
            txt_bairro.TabIndex = 22;
            // 
            // lbl_bairro
            // 
            lbl_bairro.AutoSize = true;
            lbl_bairro.Location = new Point(357, 323);
            lbl_bairro.Name = "lbl_bairro";
            lbl_bairro.Size = new Size(38, 15);
            lbl_bairro.TabIndex = 23;
            lbl_bairro.Text = "Bairro";
            // 
            // txt_cidade
            // 
            txt_cidade.Location = new Point(357, 401);
            txt_cidade.Name = "txt_cidade";
            txt_cidade.Size = new Size(245, 23);
            txt_cidade.TabIndex = 24;
            // 
            // lbl_cidade
            // 
            lbl_cidade.AutoSize = true;
            lbl_cidade.Location = new Point(357, 383);
            lbl_cidade.Name = "lbl_cidade";
            lbl_cidade.Size = new Size(44, 15);
            lbl_cidade.TabIndex = 25;
            lbl_cidade.Text = "Cidade";
            // 
            // lbl_estado
            // 
            lbl_estado.AutoSize = true;
            lbl_estado.Location = new Point(357, 443);
            lbl_estado.Name = "lbl_estado";
            lbl_estado.Size = new Size(42, 15);
            lbl_estado.TabIndex = 27;
            lbl_estado.Text = "Estado";
            // 
            // lbl_pais
            // 
            lbl_pais.AutoSize = true;
            lbl_pais.Location = new Point(41, 445);
            lbl_pais.Name = "lbl_pais";
            lbl_pais.Size = new Size(28, 15);
            lbl_pais.TabIndex = 29;
            lbl_pais.Text = "País";
            // 
            // btn_cad_cli
            // 
            btn_cad_cli.BackColor = Color.LightGreen;
            btn_cad_cli.Location = new Point(283, 561);
            btn_cad_cli.Name = "btn_cad_cli";
            btn_cad_cli.Size = new Size(75, 23);
            btn_cad_cli.TabIndex = 30;
            btn_cad_cli.Text = "Cadastrar";
            btn_cad_cli.UseVisualStyleBackColor = false;
            btn_cad_cli.Click += btn_cad_cli_Click;
            // 
            // cb_estado
            // 
            cb_estado.FormattingEnabled = true;
            cb_estado.Items.AddRange(new object[] { "Acre", "", "Alagoas", "", "Amapá", "", "Amazonas", "", "Bahia", "", "Ceará", "", "Espírito Santo", "", "Goiás", "", "Maranhão", "", "Mato Grosso", "", "Mato Grosso do Sul", "", "Minas Gerais", "", "Pará", "", "Paraíba", "", "Paraná", "", "Pernambuco", "", "Piauí", "", "Rio de Janeiro", "", "Rio Grande do Norte", "", "Rio Grande do Sul", "", "Rondônia", "", "Roraima", "", "Santa Catarina", "", "São Paulo", "", "Sergipe", "", "Tocantins" });
            cb_estado.Location = new Point(357, 463);
            cb_estado.Name = "cb_estado";
            cb_estado.Size = new Size(245, 23);
            cb_estado.TabIndex = 31;
            // 
            // btn_limpar_cli
            // 
            btn_limpar_cli.BackColor = SystemColors.ActiveCaption;
            btn_limpar_cli.Location = new Point(139, 561);
            btn_limpar_cli.Name = "btn_limpar_cli";
            btn_limpar_cli.Size = new Size(75, 23);
            btn_limpar_cli.TabIndex = 32;
            btn_limpar_cli.Text = "Limpar";
            btn_limpar_cli.UseVisualStyleBackColor = false;
            // 
            // btn_cancelar_cli
            // 
            btn_cancelar_cli.BackColor = Color.IndianRed;
            btn_cancelar_cli.Location = new Point(427, 561);
            btn_cancelar_cli.Name = "btn_cancelar_cli";
            btn_cancelar_cli.Size = new Size(75, 23);
            btn_cancelar_cli.TabIndex = 33;
            btn_cancelar_cli.Text = "Cancelar";
            btn_cancelar_cli.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.carcar;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(481, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(121, 72);
            pictureBox1.TabIndex = 34;
            pictureBox1.TabStop = false;
            // 
            // cb_pais
            // 
            cb_pais.FormattingEnabled = true;
            cb_pais.Items.AddRange(new object[] { "Afeganistão", "África do Sul", "Albânia", "Alemanha", "Andorra", "Angola", "Antígua e Barbuda", "Arábia Saudita", "Argélia", "Argentina", "Armênia", "Austrália", "Áustria", "Azerbaijão", "Bahamas", "Bahrein", "Bangladesh", "Barbados", "Belarus", "Bélgica", "Belize", "Benin", "Bolívia", "Bósnia e Herzegovina", "Botsuana", "Brasil", "Brunei", "Bulgária", "Burkina Faso", "Burundi", "Butão", "Cabo Verde", "Camarões", "Camboja", "Canadá", "Catar", "Cazaquistão", "Chade", "Chile", "China", "Chipre", "Colômbia", "Comores", "Congo", "Coreia do Sul", "Costa do Marfim", "Costa Rica", "Croácia", "Cuba", "Dinamarca", "Djibuti", "Dominica", "Egito", "El Salvador", "Emirados Árabes Unidos", "Equador", "Eritreia", "Eslováquia", "Eslovênia", "Espanha", "Estados Unidos", "Estônia", "Essuatíni", "Etiópia", "Fiji", "Filipinas", "Finlândia", "França", "Gabão", "Gâmbia", "Gana", "Geórgia", "Granada", "Grécia", "Guatemala", "Guiana", "Guiné", "Guiné-Bissau", "Guiné Equatorial", "Haiti", "Honduras", "Hungria", "Iêmen", "Ilhas Marshall", "Ilhas Salomão", "Índia", "Indonésia", "Irã", "Iraque", "Irlanda", "Islândia", "Israel", "Itália", "Jamaica", "Japão", "Jordânia", "Kiribati", "Kuwait", "Laos", "Lesoto", "Letônia", "Líbano", "Libéria", "Líbia", "Liechtenstein", "Lituânia", "Luxemburgo", "Macedônia do Norte", "Madagascar", "Malásia", "Malaui", "Maldivas", "Mali", "Malta", "Marrocos", "Maurício", "Mauritânia", "México", "Micronésia", "Mianmar", "Moçambique", "Moldávia", "Mônaco", "Mongólia", "Montenegro", "Namíbia", "Nauru", "Nepal", "Nicarágua", "Níger", "Nigéria", "Noruega", "Nova Zelândia", "Omã", "Países Baixos", "Palau", "Palestina", "Panamá", "Papua-Nova Guiné", "Paquistão", "Paraguai", "Peru", "Polônia", "Portugal", "Quênia", "Quirguistão", "Reino Unido", "República Centro-Africana", "República Democrática do Congo", "República Dominicana", "República Tcheca", "Romênia", "Ruanda", "Rússia", "Samoa", "San Marino", "Santa Lúcia", "São Cristóvão e Névis", "São Tomé e Príncipe", "São Vicente e Granadinas", "Seicheles", "Senegal", "Serra Leoa", "Sérvia", "Singapura", "Síria", "Somália", "Sri Lanka", "Sudão", "Sudão do Sul", "Suécia", "Suíça", "Suriname", "Tailândia", "Tajiquistão", "Tanzânia", "Timor-Leste", "Togo", "Tonga", "Trinidad e Tobago", "Tunísia", "Turcomenistão", "Turquia", "Tuvalu", "Ucrânia", "Uganda", "Uruguai", "Uzbequistão", "Vanuatu", "Vaticano", "Venezuela", "Vietnã", "Zâmbia", "Zimbábue" });
            cb_pais.Location = new Point(41, 463);
            cb_pais.Name = "cb_pais";
            cb_pais.Size = new Size(245, 23);
            cb_pais.TabIndex = 35;
            // 
            // rb_outro
            // 
            rb_outro.AutoSize = true;
            rb_outro.Location = new Point(41, 330);
            rb_outro.Name = "rb_outro";
            rb_outro.Size = new Size(56, 19);
            rb_outro.TabIndex = 36;
            rb_outro.TabStop = true;
            rb_outro.Text = "Outro";
            rb_outro.UseVisualStyleBackColor = true;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(647, 695);
            Controls.Add(rb_outro);
            Controls.Add(cb_pais);
            Controls.Add(pictureBox1);
            Controls.Add(btn_cancelar_cli);
            Controls.Add(btn_limpar_cli);
            Controls.Add(cb_estado);
            Controls.Add(btn_cad_cli);
            Controls.Add(lbl_pais);
            Controls.Add(lbl_estado);
            Controls.Add(lbl_cidade);
            Controls.Add(txt_cidade);
            Controls.Add(lbl_bairro);
            Controls.Add(txt_bairro);
            Controls.Add(lbl_numero);
            Controls.Add(txt_numero);
            Controls.Add(lbl_rua);
            Controls.Add(lbl_cep);
            Controls.Add(txt_rua);
            Controls.Add(txt_cep);
            Controls.Add(lbl_endereco);
            Controls.Add(txt_endereco);
            Controls.Add(lbl_genero);
            Controls.Add(lbl_email);
            Controls.Add(lbl_telefone);
            Controls.Add(rb_feminino);
            Controls.Add(rb_masculino);
            Controls.Add(lbl_data_de_nascimento);
            Controls.Add(dtp_cliente);
            Controls.Add(lbl_nome_cliente);
            Controls.Add(txt_email);
            Controls.Add(txt_telefone);
            Controls.Add(lbl_codigo_cliente);
            Controls.Add(txt_nome_cliente);
            Controls.Add(txt_codigo_cliente);
            DoubleBuffered = true;
            Name = "CadCliente";
            Text = "CadCliente";
            Load += CadCliente_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_codigo_cliente;
        private TextBox txt_nome_cliente;
        private Label lbl_codigo_cliente;
        private TextBox txt_telefone;
        private TextBox txt_email;
        private Label lbl_nome_cliente;
        private DateTimePicker dtp_cliente;
        private Label lbl_data_de_nascimento;
        private RadioButton rb_masculino;
        private RadioButton rb_feminino;
        private Label lbl_telefone;
        private Label lbl_email;
        private Label lbl_genero;
        private TextBox txt_endereco;
        private Label lbl_endereco;
        private TextBox txt_cep;
        private TextBox txt_rua;
        private Label lbl_cep;
        private Label lbl_rua;
        private TextBox txt_numero;
        private Label lbl_numero;
        private TextBox txt_bairro;
        private Label lbl_bairro;
        private TextBox txt_cidade;
        private Label lbl_cidade;
        private Label lbl_estado;
        private Label lbl_pais;
        private Button btn_cad_cli;
        private ComboBox cb_estado;
        private Button btn_limpar_cli;
        private Button btn_cancelar_cli;
        private PictureBox pictureBox1;
        private ComboBox cb_pais;
        private RadioButton rb_outro;
    }
}