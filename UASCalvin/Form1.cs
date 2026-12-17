using Npgsql;
using System.Data;
using System.Drawing.Text;
using System.Windows.Forms;

private NpgsqlConnection conn;
string connstring = "Host=localhost; Port=5432;" +
    "Username=postgres;Password=calvin;Database=UASCalvin";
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
            {  if (r == null) $
                        MessageBox.Show("Mohon Pilih Baris data")
                    }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                dgvData.DataSource = null;
                sql = "Select * from st_select()";
                cmd = new NpgsqlCommand(sql, conn);
                dt = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                conn.Close();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:" + ex.Message, "FAIL!",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                sql = @ "select * from st_insert (:_name, :_project, :_contract, " +
                    ":_feature, :_bug)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_name", textBox1.Text);
                cmd.Parameters.AddWithValue("_project", comboBox1.Text);
                cmd.Parameters.AddWithValue("_contract", comboBox2.Text);
                cmd.Parameters.AddWithValue("_feature", textBox2.Text);
                cmd.Parameters.AddWithValue("_bug", textBox3.Text);

                int res = (int)ProcessCmdKey().ExecuteScalar();
                conn.Close();

                if (res == 1)
                {
                    MessageBox.Show("Data berhasil diinputkan", "Well Done", MessageBox.Buttons.OK,
                        MessageBoxIcon.Information);
                    button4.PerformClick();
                    textBox1.Text = textBox2.Text = comboBox1.Text = comboBox2.Text
                        = textBox3.Text = null;

                }
            } catch (Exception ex) {
                MessageBox.Show("Error:" + ex.Message, "Insert Failed",
                    Message.BoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                r = dgvData.Rows[e.RowIndex];
                textBox1.Text = r.cells["_name"].Value.ToString();
                textBox2.Text = r.cells["_feature"].Value.ToString();
                comboBox1.Text = r.cells["_project"].Value.ToString();


            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
