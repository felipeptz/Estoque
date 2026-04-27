namespace Estoque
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
            dgvEstoque = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            nome = new DataGridViewTextBoxColumn();
            setor = new DataGridViewTextBoxColumn();
            qntd = new DataGridViewTextBoxColumn();
            txtNome = new TextBox();
            lblModo = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            numQuantidade = new NumericUpDown();
            txtSetor = new TextBox();
            btLimpar = new Button();
            btSalvar = new Button();
            btRemover = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).BeginInit();
            SuspendLayout();
            // 
            // dgvEstoque
            // 
            dgvEstoque.AllowUserToAddRows = false;
            dgvEstoque.AllowUserToDeleteRows = false;
            dgvEstoque.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvEstoque.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEstoque.Columns.AddRange(new DataGridViewColumn[] { id, nome, setor, qntd });
            dgvEstoque.Location = new Point(12, 12);
            dgvEstoque.Name = "dgvEstoque";
            dgvEstoque.ReadOnly = true;
            dgvEstoque.Size = new Size(702, 426);
            dgvEstoque.TabIndex = 0;
            dgvEstoque.CellClick += dgvEstoque_CellClick;
            // 
            // id
            // 
            id.HeaderText = "ID";
            id.Name = "id";
            id.ReadOnly = true;
            // 
            // nome
            // 
            nome.HeaderText = "Nome";
            nome.Name = "nome";
            nome.ReadOnly = true;
            // 
            // setor
            // 
            setor.HeaderText = "Setor";
            setor.Name = "setor";
            setor.ReadOnly = true;
            // 
            // qntd
            // 
            qntd.HeaderText = "Quantidade";
            qntd.Name = "qntd";
            qntd.ReadOnly = true;
            // 
            // txtNome
            // 
            txtNome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtNome.Font = new Font("Segoe UI", 18F);
            txtNome.Location = new Point(963, 149);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(156, 39);
            txtNome.TabIndex = 1;
            // 
            // lblModo
            // 
            lblModo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblModo.Font = new Font("Segoe UI", 18F);
            lblModo.Location = new Point(720, 60);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(399, 35);
            lblModo.TabIndex = 2;
            lblModo.Text = "Cadastro";
            lblModo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(744, 152);
            label1.Name = "label1";
            label1.Size = new Size(213, 32);
            label1.TabIndex = 3;
            label1.Text = "Nome do material:";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(808, 192);
            label2.Name = "label2";
            label2.Size = new Size(144, 32);
            label2.TabIndex = 4;
            label2.Text = "Quantidade:";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.Location = new Point(788, 233);
            label3.Name = "label3";
            label3.Size = new Size(164, 32);
            label3.TabIndex = 5;
            label3.Text = "Setor Destino:";
            // 
            // numQuantidade
            // 
            numQuantidade.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            numQuantidade.Font = new Font("Segoe UI", 18F);
            numQuantidade.Location = new Point(963, 190);
            numQuantidade.Name = "numQuantidade";
            numQuantidade.Size = new Size(156, 39);
            numQuantidade.TabIndex = 6;
            // 
            // txtSetor
            // 
            txtSetor.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSetor.Font = new Font("Segoe UI", 18F);
            txtSetor.Location = new Point(963, 230);
            txtSetor.Name = "txtSetor";
            txtSetor.Size = new Size(156, 39);
            txtSetor.TabIndex = 7;
            // 
            // btLimpar
            // 
            btLimpar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btLimpar.Font = new Font("Segoe UI", 18F);
            btLimpar.Location = new Point(764, 305);
            btLimpar.Name = "btLimpar";
            btLimpar.Size = new Size(170, 56);
            btLimpar.TabIndex = 8;
            btLimpar.Text = "&Limpar";
            btLimpar.UseVisualStyleBackColor = true;
            // 
            // btSalvar
            // 
            btSalvar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btSalvar.Font = new Font("Segoe UI", 18F);
            btSalvar.Location = new Point(940, 305);
            btSalvar.Name = "btSalvar";
            btSalvar.Size = new Size(170, 56);
            btSalvar.TabIndex = 9;
            btSalvar.Text = "&Salvar";
            btSalvar.UseVisualStyleBackColor = true;
            btSalvar.Click += btSalvar_Click;
            // 
            // btRemover
            // 
            btRemover.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btRemover.Font = new Font("Segoe UI", 18F);
            btRemover.Location = new Point(849, 367);
            btRemover.Name = "btRemover";
            btRemover.Size = new Size(170, 55);
            btRemover.TabIndex = 10;
            btRemover.Text = "E&xcluir";
            btRemover.UseVisualStyleBackColor = true;
            btRemover.Click += btRemover_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1131, 450);
            Controls.Add(btRemover);
            Controls.Add(btSalvar);
            Controls.Add(btLimpar);
            Controls.Add(txtSetor);
            Controls.Add(numQuantidade);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblModo);
            Controls.Add(txtNome);
            Controls.Add(dgvEstoque);
            Name = "Form1";
            Text = "Sistema de Gestão de Itens";
            FormClosing += Form1_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dgvEstoque).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantidade).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvEstoque;
        private TextBox txtNome;
        private Label lblModo;
        private Label label1;
        private Label label2;
        private Label label3;
        private NumericUpDown numQuantidade;
        private TextBox txtSetor;
        private Button btLimpar;
        private Button btSalvar;
        private Button btRemover;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn nome;
        private DataGridViewTextBoxColumn setor;
        private DataGridViewTextBoxColumn qntd;
    }
}
