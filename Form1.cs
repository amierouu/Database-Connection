using System.Data;
using System.Data.OleDb;
using System.Drawing.Text;

namespace Database_Connection
{
    public partial class Form1 : Form
    {
        OleDbConnection? myConn;
        OleDbDataAdapter? da;
        OleDbCommand? cmd;
        DataSet? ds;
        int indexRow;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            myConn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\bulaw\\OneDrive\\Documents\\SchoolDatabase.accdb");
            ds = new DataSet();
            myConn.Open();
            System.Windows.Forms.MessageBox.Show("Connected Successfully!");
            myConn.Close();
        }

        private void load_data_Click(object sender, EventArgs e)
        {
            myConn = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\\Users\\bulaw\\OneDrive\\Documents\\SchoolDatabase.accdb");

            da = new OleDbDataAdapter("SELECT *FROM Student", myConn);
            ds = new DataSet();
            myConn.Open();
            da.Fill(ds, "Student");
            dataGridView1.DataSource = ds.Tables["Student"];
            myConn.Close();
        }

        private void Insert_Click(object sender, EventArgs e)
        {
            string query = "Insert into Student (LastName, FirstName) values (@LName, @FName)";
            cmd = new OleDbCommand(query, myConn);
            cmd.Parameters.AddWithValue("@LName", textBox2.Text);
            cmd.Parameters.AddWithValue("@FName", textBox3.Text);
            myConn.Open();
            cmd.ExecuteNonQuery();
            myConn.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            indexRow = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[indexRow];
            textBox1.Text = row.Cells[0].Value.ToString();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            string query = "Delete from Student where StudentID = @id";
            cmd = new OleDbCommand(query, myConn);
            cmd.Parameters.AddWithValue("@id", dataGridView1.CurrentRow.Cells[0].Value);
            myConn.Open();
            cmd.ExecuteNonQuery();
            myConn.Close();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            string query = "Update Student Set LastName = @LName Where StudentID = @id";
            cmd = new OleDbCommand(query, myConn);
            cmd.Parameters.AddWithValue("@LName", textBox2.Text);
            cmd.Parameters.AddWithValue("@id", Convert.ToInt32(textBox1.Text));
            myConn.Open();
            cmd.ExecuteNonQuery();
            myConn.Close();
        }
    }
}
