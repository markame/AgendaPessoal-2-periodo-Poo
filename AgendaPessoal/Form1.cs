using AgendaPessoal.Modelo;
using Microsoft.Data.Sqlite;
namespace AgendaPessoal

{
    public partial class Form1 : Form
    {
        Pessoa pessoa = new Pessoa();
        static SqliteCommand command;
        public Form1()
        {
            InitializeComponent();
            PList();


        }

        private void txbEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            pessoa.Nome = txbNome.Text;
            pessoa.Sobrenome = txbSobrenome.Text;
            pessoa.Telefone = txbTelefone.Text;
            pessoa.Email = txbEmail.Text;
            string mensagem = pessoa.Salvar(pessoa);
            List<Pessoa> pessoas = Pessoa.Listar();
            MessageBox.Show(mensagem, "Pessoa salva", MessageBoxButtons.OK);
            PList();
        }

        private void PList()
        {
            dtgPessoa.DataSource = Pessoa.Listar();
        }

        private void dtgPessoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgPessoa.Rows[e.RowIndex];
                txbId.Text = row.Cells["Id"].Value.ToString();
                txbNome.Text = row.Cells["Nome"].Value.ToString();
                txbSobrenome.Text = row.Cells["Sobrenome"].Value.ToString();
                txbTelefone.Text = row.Cells["Telefone"].Value.ToString();
                txbEmail.Text = row.Cells["Email"].Value.ToString();
                btAtualiza.Visible = true;
                txbId.Enabled = false;
            }
        }

        private void btAtualiza_Click(object sender, EventArgs e)
        {
                   pessoa.Id = int.Parse(txbId.Text);
                   pessoa.Nome = txbNome.Text;
                   pessoa.Sobrenome = txbSobrenome.Text;
                   pessoa.Telefone = txbTelefone.Text;
                   pessoa.Email = txbEmail.Text;
                   string mensagem = pessoa.Editar(pessoa);
                   MessageBox.Show(mensagem, "Pessoa Atualizada", MessageBoxButtons.OK);
            PList();
        }
    }
}
