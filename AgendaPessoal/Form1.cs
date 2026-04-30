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
            MessageBox.Show(mensagem,"Pessoa salva",MessageBoxButtons.OK);
            PList();
        }

        private void PList()
        {
            dtgPessoa.DataSource = Pessoa.Listar();
        }
       
    }
}
