namespace AgendaPessoal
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
            panel1 = new Panel();
            btAtualiza = new Button();
            dtgPessoa = new DataGridView();
            button1 = new Button();
            txbEmail = new TextBox();
            txbTelefone = new TextBox();
            txbSobrenome = new TextBox();
            txbNome = new TextBox();
            txbId = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dtgPessoa).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btAtualiza);
            panel1.Controls.Add(dtgPessoa);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(txbEmail);
            panel1.Controls.Add(txbTelefone);
            panel1.Controls.Add(txbSobrenome);
            panel1.Controls.Add(txbNome);
            panel1.Controls.Add(txbId);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(670, 649);
            panel1.TabIndex = 0;
            // 
            // btAtualiza
            // 
            btAtualiza.Location = new Point(428, 290);
            btAtualiza.Name = "btAtualiza";
            btAtualiza.Size = new Size(75, 23);
            btAtualiza.TabIndex = 12;
            btAtualiza.Text = "Atualizar";
            btAtualiza.UseVisualStyleBackColor = true;
            btAtualiza.Visible = false;
            btAtualiza.Click += btAtualiza_Click;
            // 
            // dtgPessoa
            // 
            dtgPessoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dtgPessoa.Location = new Point(34, 349);
            dtgPessoa.Name = "dtgPessoa";
            dtgPessoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dtgPessoa.Size = new Size(608, 272);
            dtgPessoa.TabIndex = 11;
            dtgPessoa.CellClick += dtgPessoa_CellClick;
            // 
            // button1
            // 
            button1.Location = new Point(521, 290);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 10;
            button1.Text = "Salvar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txbEmail
            // 
            txbEmail.Font = new Font("Segoe UI", 16F);
            txbEmail.Location = new Point(212, 235);
            txbEmail.Name = "txbEmail";
            txbEmail.Size = new Size(384, 36);
            txbEmail.TabIndex = 9;
            txbEmail.TextChanged += txbEmail_TextChanged;
            // 
            // txbTelefone
            // 
            txbTelefone.Font = new Font("Segoe UI", 16F);
            txbTelefone.Location = new Point(234, 185);
            txbTelefone.Name = "txbTelefone";
            txbTelefone.Size = new Size(362, 36);
            txbTelefone.TabIndex = 8;
            // 
            // txbSobrenome
            // 
            txbSobrenome.Font = new Font("Segoe UI", 16F);
            txbSobrenome.Location = new Point(272, 139);
            txbSobrenome.Name = "txbSobrenome";
            txbSobrenome.Size = new Size(324, 36);
            txbSobrenome.TabIndex = 7;
            // 
            // txbNome
            // 
            txbNome.Font = new Font("Segoe UI", 16F);
            txbNome.Location = new Point(208, 93);
            txbNome.Name = "txbNome";
            txbNome.Size = new Size(388, 36);
            txbNome.TabIndex = 6;
            // 
            // txbId
            // 
            txbId.Font = new Font("Segoe UI", 16F);
            txbId.Location = new Point(167, 53);
            txbId.Name = "txbId";
            txbId.Size = new Size(429, 36);
            txbId.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20F);
            label5.Location = new Point(118, 221);
            label5.Name = "label5";
            label5.Size = new Size(88, 37);
            label5.TabIndex = 4;
            label5.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(115, 171);
            label4.Name = "label4";
            label4.Size = new Size(122, 37);
            label4.TabIndex = 3;
            label4.Text = "Telefone:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(118, 125);
            label3.Name = "label3";
            label3.Size = new Size(160, 37);
            label3.TabIndex = 2;
            label3.Text = "Sobrenome:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 20F);
            label2.Location = new Point(115, 79);
            label2.Name = "label2";
            label2.Size = new Size(96, 37);
            label2.TabIndex = 1;
            label2.Text = "Nome:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F);
            label1.Location = new Point(115, 42);
            label1.Name = "label1";
            label1.Size = new Size(46, 37);
            label1.TabIndex = 0;
            label1.Text = "Id:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 673);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dtgPessoa).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txbId;
        private TextBox txbEmail;
        private TextBox txbTelefone;
        private TextBox txbSobrenome;
        private TextBox txbNome;
        private Button button1;
        private DataGridView dtgPessoa;
        private Button btAtualiza;
    }
}
