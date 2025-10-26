namespace ContadorCrescenteDecrescente
{
    partial class frmContadorCrescenteDecrescente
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
            lblTitulo = new Label();
            lblNumeroInicial = new Label();
            txtNumeroInicial = new TextBox();
            lblNumeroFinal = new Label();
            txtNumeroFinal = new TextBox();
            listContagem = new ListBox();
            lblListarContagem = new Label();
            btnRealizarContagem = new Button();
            btnLimparForm = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(151, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(459, 33);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Contador Crescente Decrescente";
            // 
            // lblNumeroInicial
            // 
            lblNumeroInicial.AutoSize = true;
            lblNumeroInicial.Location = new Point(12, 94);
            lblNumeroInicial.Name = "lblNumeroInicial";
            lblNumeroInicial.Size = new Size(297, 20);
            lblNumeroInicial.TabIndex = 1;
            lblNumeroInicial.Text = "Digite um Número Para Iniciar a Contagem:";
            // 
            // txtNumeroInicial
            // 
            txtNumeroInicial.Location = new Point(306, 91);
            txtNumeroInicial.Name = "txtNumeroInicial";
            txtNumeroInicial.Size = new Size(482, 27);
            txtNumeroInicial.TabIndex = 2;
            // 
            // lblNumeroFinal
            // 
            lblNumeroFinal.AutoSize = true;
            lblNumeroFinal.Location = new Point(12, 150);
            lblNumeroFinal.Name = "lblNumeroFinal";
            lblNumeroFinal.Size = new Size(312, 20);
            lblNumeroFinal.TabIndex = 3;
            lblNumeroFinal.Text = "Digite um Número Para Finalizar a Contagem:";
            // 
            // txtNumeroFinal
            // 
            txtNumeroFinal.Location = new Point(330, 147);
            txtNumeroFinal.Name = "txtNumeroFinal";
            txtNumeroFinal.Size = new Size(458, 27);
            txtNumeroFinal.TabIndex = 4;
            // 
            // listContagem
            // 
            listContagem.FormattingEnabled = true;
            listContagem.Location = new Point(12, 242);
            listContagem.Name = "listContagem";
            listContagem.Size = new Size(776, 404);
            listContagem.TabIndex = 5;
            // 
            // lblListarContagem
            // 
            lblListarContagem.AutoSize = true;
            lblListarContagem.Font = new Font("Arial", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblListarContagem.Location = new Point(254, 196);
            lblListarContagem.Name = "lblListarContagem";
            lblListarContagem.Size = new Size(247, 33);
            lblListarContagem.TabIndex = 6;
            lblListarContagem.Text = "Listar Contagem:";
            // 
            // btnRealizarContagem
            // 
            btnRealizarContagem.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRealizarContagem.Location = new Point(106, 694);
            btnRealizarContagem.Name = "btnRealizarContagem";
            btnRealizarContagem.Size = new Size(271, 75);
            btnRealizarContagem.TabIndex = 7;
            btnRealizarContagem.Text = "Clique Aqui para Contar";
            btnRealizarContagem.UseVisualStyleBackColor = true;
            btnRealizarContagem.Click += btnRealizarContagem_Click;
            // 
            // btnLimparForm
            // 
            btnLimparForm.Font = new Font("Arial", 9F, FontStyle.Bold);
            btnLimparForm.Location = new Point(383, 694);
            btnLimparForm.Name = "btnLimparForm";
            btnLimparForm.Size = new Size(271, 75);
            btnLimparForm.TabIndex = 8;
            btnLimparForm.Text = "Clique Aqui para limpar a Tela";
            btnLimparForm.UseVisualStyleBackColor = true;
            btnLimparForm.Click += btnLimparForm_Click;
            // 
            // frmContadorCrescenteDecrescente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 805);
            Controls.Add(btnLimparForm);
            Controls.Add(btnRealizarContagem);
            Controls.Add(lblListarContagem);
            Controls.Add(listContagem);
            Controls.Add(txtNumeroFinal);
            Controls.Add(lblNumeroFinal);
            Controls.Add(txtNumeroInicial);
            Controls.Add(lblNumeroInicial);
            Controls.Add(lblTitulo);
            Name = "frmContadorCrescenteDecrescente";
            Text = "Contador Crescente Decrescente";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblNumeroInicial;
        private TextBox txtNumeroInicial;
        private Label lblNumeroFinal;
        private TextBox txtNumeroFinal;
        private ListBox listContagem;
        private Label lblListarContagem;
        private Button btnRealizarContagem;
        private Button btnLimparForm;
    }
}
