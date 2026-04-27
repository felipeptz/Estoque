namespace Estoque
{
    public partial class Form1 : Form
    {
        string[,] alunos = new string[2, 2];
        string[,] lista = new string[1000, 3];
        string caminho = "lista-estoque.txt";
        int qtd = 0;
        bool isEdição = false;


        public Form1()
        {
            InitializeComponent();
            CarregarDados();
            btRemover.Visible = false;

            alunos[0, 0] = "Felipe Patez Pelegrino";
            alunos[0, 1] = "13";
            alunos[1, 0] = "Vitor de Oliveira Maciel";
            alunos[1, 1] = "35";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show($"Trabalho de {alunos[0, 0]}, nº {alunos[0, 1]} e {alunos[1, 0]}, nº {alunos[1, 1]}, prova do 2B");
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            string nome = txtNome.Text;
            string setor = txtSetor.Text;
            int qntd = (int)numQuantidade.Value;

            if (!(nome.Length > 0 && setor.Length > 0))
            {
                MessageBox.Show("Preencha os campos corretamente!");
                return;
            }
            if (!isEdição)
            {
                Cadastrar(nome, setor, qntd);
            }
            else
            {
                int linha = getLinha();
                int index = Convert.ToInt32(getValor(linha, "id")) - 1;
                lista[index, 0] = nome;
                lista[index, 1] = setor;
                lista[index, 2] = qntd.ToString();


            }
            AtualizarGrid();
            LimparCampos();
            SalvarDados();

        }

        void Cadastrar(string nome, string setor, int qntd)
        {
            lista[qtd, 0] = nome;
            lista[qtd, 1] = setor;
            lista[qtd, 2] = qntd.ToString();
            qtd++;

        }

        string getValor(int linha, string campo)
        {
            return dgvEstoque.Rows[linha].Cells[campo].Value + " ";
        }
        int getLinha()
        {
            int linha = dgvEstoque.SelectedCells[0].RowIndex;
            return linha;
        }
        void AtualizarGrid()
        {
            dgvEstoque.Rows.Clear();
            for (int i = 0; i < qtd; i++)
            {
                DataGridViewRow linha = new DataGridViewRow();
                linha.CreateCells(dgvEstoque);
                linha.Cells[0].Value = i + 1;
                linha.Cells[1].Value = lista[i, 0];
                linha.Cells[2].Value = lista[i, 1];
                linha.Cells[3].Value = lista[i, 2];

                dgvEstoque.Rows.Add(linha);


            }
        }
        void LimparCampos()
        {
            txtNome.Clear();
            txtSetor.Clear();
            numQuantidade.Value = 0;
            isEdição = false;
            btRemover.Visible = false;
            lblModo.Text = "Cadastro";
        }
        void SalvarDados()
        {
            if (File.Exists(caminho))
            {
                File.Delete(caminho);
            }
            using (StreamWriter writer = new StreamWriter(caminho))
            {
                for (int i = 0; i < qtd; i++)
                {
                    writer.WriteLine($"{lista[i, 0]}; {lista[i, 1]}; {lista[i,2]}");
                }
            }
        }

        private void dgvEstoque_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            isEdição = true;
            btRemover.Visible = true;
            lblModo.Text = "Edição";

            int linha = getLinha();
            txtNome.Text = getValor(linha, "nome");
            txtSetor.Text = getValor(linha, "setor");
            numQuantidade.Value = Convert.ToInt32(getValor(linha, "qntd"));
        }

        private void btRemover_Click(object sender, EventArgs e)
        {
            int linha = getLinha();
            int index = Convert.ToInt32(getValor(linha, "id")) - 1;

            string nome = getValor(linha, "nome");

            DialogResult r = MessageBox.Show(
                $"Deseja mesmo excluir o contato {nome}",
                "Lista Telefônica",
                MessageBoxButtons.YesNo);

            if (r == DialogResult.Yes)
            {
                for (int i = index; i < qtd - 1; i++)
                {
                    lista[i, 0] = lista[i + 1, 0];
                    lista[i, 1] = lista[i + 1, 1];
                }

                qtd--;
                AtualizarGrid();
                LimparCampos();
                SalvarDados();
            }

        }
        void CarregarDados()
        {

            FileStream arq;
            if (!File.Exists(caminho))
            {
                arq = File.Create(caminho);
                arq.Close();
            }
            foreach (string line in File.ReadLines(caminho))
            {
                string[] dados = line.Split(';');
                Cadastrar(dados[0], dados[1], Convert.ToInt32(dados[2]));
            }
            AtualizarGrid();
        }
    }
}



