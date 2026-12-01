namespace SistemaMecanica_KD
{
    partial class Form1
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
            txt_login = new TextBox();
            txt_senha = new TextBox();
            lbl_login = new Label();
            lbl_senha = new Label();
            btn_entrar = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txt_login
            // 
            txt_login.Location = new Point(52, 177);
            txt_login.Name = "txt_login";
            txt_login.Size = new Size(235, 23);
            txt_login.TabIndex = 0;
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(52, 246);
            txt_senha.Name = "txt_senha";
            txt_senha.PasswordChar = '*';
            txt_senha.Size = new Size(235, 23);
            txt_senha.TabIndex = 1;
            txt_senha.UseSystemPasswordChar = true;
            // 
            // lbl_login
            // 
            lbl_login.AutoSize = true;
            lbl_login.Location = new Point(52, 159);
            lbl_login.Name = "lbl_login";
            lbl_login.Size = new Size(37, 15);
            lbl_login.TabIndex = 2;
            lbl_login.Text = "Login";
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.Location = new Point(52, 228);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(39, 15);
            lbl_senha.TabIndex = 3;
            lbl_senha.Text = "Senha";
            // 
            // btn_entrar
            // 
            btn_entrar.BackColor = SystemColors.ActiveCaption;
            btn_entrar.Location = new Point(122, 305);
            btn_entrar.Name = "btn_entrar";
            btn_entrar.Size = new Size(79, 27);
            btn_entrar.TabIndex = 4;
            btn_entrar.Text = "Entrar";
            btn_entrar.UseVisualStyleBackColor = false;
            btn_entrar.Click += btn_entrar_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.Rei_dos_Motores__1_;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(40, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(276, 144);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(340, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btn_entrar);
            Controls.Add(lbl_senha);
            Controls.Add(lbl_login);
            Controls.Add(txt_senha);
            Controls.Add(txt_login);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_login;
        private TextBox txt_senha;
        private Label lbl_login;
        private Label lbl_senha;
        private Button btn_entrar;
        private PictureBox pictureBox1;
    }
}
