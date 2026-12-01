namespace DS_Projeto
{
    partial class frmTelaInicial
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbl_nome = new Label();
            txt_nome = new TextBox();
            txt_senha = new TextBox();
            lbl_senha = new Label();
            btn_cadastrar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbl_nome
            // 
            lbl_nome.AutoSize = true;
            lbl_nome.Font = new Font("Mongolian Baiti", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_nome.Location = new Point(28, 159);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(45, 16);
            lbl_nome.TabIndex = 0;
            lbl_nome.Text = "Nome";
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(28, 182);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(264, 23);
            txt_nome.TabIndex = 1;
            txt_nome.TextChanged += textBox1_TextChanged;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(28, 264);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(264, 23);
            txt_senha.TabIndex = 2;
            txt_senha.UseSystemPasswordChar = true;
            txt_senha.TextChanged += textBox2_TextChanged;
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.Font = new Font("Mongolian Baiti", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbl_senha.Location = new Point(28, 245);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(45, 16);
            lbl_senha.TabIndex = 3;
            lbl_senha.Text = "Senha";
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.BackColor = SystemColors.ActiveCaption;
            btn_cadastrar.Font = new Font("Mongolian Baiti", 11F);
            btn_cadastrar.ForeColor = SystemColors.ControlText;
            btn_cadastrar.Location = new Point(114, 336);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(92, 30);
            btn_cadastrar.TabIndex = 4;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = false;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.日本語を勉強して;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(48, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(221, 127);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // frmTelaInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(318, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btn_cadastrar);
            Controls.Add(lbl_senha);
            Controls.Add(txt_senha);
            Controls.Add(txt_nome);
            Controls.Add(lbl_nome);
            Name = "frmTelaInicial";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbl_nome;
        private TextBox txt_nome;
        private TextBox txt_senha;
        private Label lbl_senha;
        private Button btn_cadastrar;
        private PictureBox pictureBox1;
    }
}
