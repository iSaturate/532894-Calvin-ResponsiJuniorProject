using Npgsql;
using System.Data;
using System.Drawing.Text;
using System.Windows.Forms;

private NpgsqlConnection conn;
string connstring = "Host = localhost; Port = 5432"; + "Username = postgres; Password = calvin; Database = UASCalvin ";
public DataTable dt;
public static NpgsqlCommand cmd;
private string sql = null;
private DataGridViewRow r;
private void Form1_Load (object sender, EventArgs e)
{ conn = new NpgsqlConnection (connstring); }



namespace UASCalvin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
