namespace Estoque
{
    public partial class Form1 : Form
    {
        string[,] alunos = new string[2, 2];
        
        public Form1()
        {
            InitializeComponent();

            alunos[0, 0] = "Felipe Patez Pelegrino";
            alunos[0, 1] = "13";
            alunos[1, 0] = "Vitor de Oliveira Maciel";
            alunos[1, 1] = "35";
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show($"Trabalho de {alunos[0, 0]}, nº {alunos[0,1]} e {alunos[1, 0]}, nº {alunos[1, 1]}, prova do 2B");
        }
    }
}
