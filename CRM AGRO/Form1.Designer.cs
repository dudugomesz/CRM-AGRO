namespace CRM_AGRO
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
            Nome_empresa = new Label();
            txtNomeEmpresa = new TextBox();
            txtCatego_client = new TextBox();
            Catego_cliente = new Label();
            txtPessoaCtt = new TextBox();
            P_contato = new Label();
            txtFormaContato = new TextBox();
            forma_ctt = new Label();
            Loc_cliente = new Label();
            Status_cliente = new Label();
            comboBox1 = new ComboBox();
            label1 = new Label();
            button_salvar = new Button();
            txtLocCliente = new TextBox();
            SuspendLayout();
            // 
            // Nome_empresa
            // 
            Nome_empresa.AutoSize = true;
            Nome_empresa.Location = new Point(306, 168);
            Nome_empresa.Name = "Nome_empresa";
            Nome_empresa.Size = new Size(159, 25);
            Nome_empresa.TabIndex = 0;
            Nome_empresa.Text = "Nome da empresa";
            Nome_empresa.Click += Nome_empresa_Click;
            // 
            // txtNomeEmpresa
            // 
            txtNomeEmpresa.Location = new Point(306, 196);
            txtNomeEmpresa.Name = "txtNomeEmpresa";
            txtNomeEmpresa.Size = new Size(183, 31);
            txtNomeEmpresa.TabIndex = 1;
            txtNomeEmpresa.TextChanged += txtNomeEmpresa_TextChanged;
            // 
            // txtCatego_client
            // 
            txtCatego_client.Location = new Point(306, 284);
            txtCatego_client.Name = "txtCatego_client";
            txtCatego_client.Size = new Size(183, 31);
            txtCatego_client.TabIndex = 2;
            // 
            // Catego_cliente
            // 
            Catego_cliente.AutoSize = true;
            Catego_cliente.Location = new Point(306, 256);
            Catego_cliente.Name = "Catego_cliente";
            Catego_cliente.Size = new Size(170, 25);
            Catego_cliente.TabIndex = 3;
            Catego_cliente.Text = "Categoria do cliente";
            // 
            // txtPessoaCtt
            // 
            txtPessoaCtt.Location = new Point(544, 196);
            txtPessoaCtt.Name = "txtPessoaCtt";
            txtPessoaCtt.Size = new Size(183, 31);
            txtPessoaCtt.TabIndex = 4;
            // 
            // P_contato
            // 
            P_contato.AutoSize = true;
            P_contato.Location = new Point(544, 168);
            P_contato.Name = "P_contato";
            P_contato.Size = new Size(157, 25);
            P_contato.TabIndex = 5;
            P_contato.Text = "Pessoa de contato\r\n";
            // 
            // txtFormaContato
            // 
            txtFormaContato.Location = new Point(544, 284);
            txtFormaContato.Name = "txtFormaContato";
            txtFormaContato.Size = new Size(183, 31);
            txtFormaContato.TabIndex = 7;
            // 
            // forma_ctt
            // 
            forma_ctt.AutoSize = true;
            forma_ctt.Location = new Point(547, 256);
            forma_ctt.Name = "forma_ctt";
            forma_ctt.Size = new Size(154, 25);
            forma_ctt.TabIndex = 8;
            forma_ctt.Text = "Forma de contato";
            // 
            // Loc_cliente
            // 
            Loc_cliente.AutoSize = true;
            Loc_cliente.Location = new Point(306, 353);
            Loc_cliente.Name = "Loc_cliente";
            Loc_cliente.Size = new Size(183, 25);
            Loc_cliente.TabIndex = 10;
            Loc_cliente.Text = "Localização do cliente";
            // 
            // Status_cliente
            // 
            Status_cliente.AutoSize = true;
            Status_cliente.Location = new Point(546, 351);
            Status_cliente.Name = "Status_cliente";
            Status_cliente.Size = new Size(142, 25);
            Status_cliente.TabIndex = 12;
            Status_cliente.Text = "Status do cliente";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Ativo", "Inativo", "Potencial", "Em negociação" });
            comboBox1.Location = new Point(544, 379);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(182, 33);
            comboBox1.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(385, 34);
            label1.Name = "label1";
            label1.Size = new Size(249, 45);
            label1.TabIndex = 14;
            label1.Text = "Cadastro cliente";
            // 
            // button_salvar
            // 
            button_salvar.Location = new Point(460, 453);
            button_salvar.Name = "button_salvar";
            button_salvar.Size = new Size(112, 34);
            button_salvar.TabIndex = 15;
            button_salvar.Text = "Salvar";
            button_salvar.UseVisualStyleBackColor = true;
            button_salvar.Click += button_salvar_Click;
            // 
            // txtLocCliente
            // 
            txtLocCliente.Location = new Point(306, 381);
            txtLocCliente.Name = "txtLocCliente";
            txtLocCliente.Size = new Size(183, 31);
            txtLocCliente.TabIndex = 16;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1014, 518);
            Controls.Add(txtLocCliente);
            Controls.Add(button_salvar);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(Status_cliente);
            Controls.Add(Loc_cliente);
            Controls.Add(forma_ctt);
            Controls.Add(txtFormaContato);
            Controls.Add(P_contato);
            Controls.Add(txtPessoaCtt);
            Controls.Add(Catego_cliente);
            Controls.Add(txtCatego_client);
            Controls.Add(txtNomeEmpresa);
            Controls.Add(Nome_empresa);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Nome_empresa;
        private TextBox txtNomeEmpresa;
        private TextBox txtCatego_client;
        private Label Catego_cliente;
        private TextBox txtPessoaCtt;
        private Label P_contato;
        private TextBox txtFormaContato;
        private Label forma_ctt;
        private Label Loc_cliente;
        private Label Status_cliente;
        private ComboBox comboBox1;
        private Label label1;
        private Button button_salvar;
        private TextBox txtLocCliente;
    }
}
