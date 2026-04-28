using Npgsql;
namespace main_project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        public NpgsqlConnection con;
        int id;
        public void MyLoad()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            con = new NpgsqlConnection("Server=localhost;Port=5432;UserID=postgres;Password=postpass;Database=n1k1t0s");
            con.Open();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            MyLoad();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormProduct fp = new FormProduct(con,id);
            fp.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormClient fc = new FormClient(con,id);
            fc.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }
    }
}
