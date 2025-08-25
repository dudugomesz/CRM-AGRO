namespace CRM_AGRO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public class cliente
        {
            string nome_empresa { get; set; }
            string categoria_cliente { get; set; }
            string pessoa_contato { get; set; }
            string forma_contato { get; set; }
            string localizacao_cliente { get; set; }
            string status_cliente { get; set; }

            MessageBox.Show("Cliente adicionado com sucesso!");
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button_salvar_Click(object sender, EventArgs e)
        {
            
           
                Nome_empresa = txtNomeEmpresa.Text;
                categoria_cliente = txtCatego_client.Text;
                pessoa_contato = txtPessoaCtt.Text;
                forma_contato = txtFormaContato.Text;
                localizacao_cliente = txtLocCliente.Text;
                status_cliente = comboBox1.Text;
            
        }
    }
}
