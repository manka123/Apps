using System.Data.SqlClient;
using Microsoft.VisualBasic.ApplicationServices;
using System.Data;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace School

{
    public partial class School : Form
    {
        public School()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var _con = new SqlConnection("Data Source = KLABSQLW19S1, 49172; Initial Catalog = AbdRomanSchool; Integrated Security = True; TrustServerCertificate = True;");
            var _adapter = new SqlDataAdapter("SELECT * FROM Studentss", _con);
            var _dt = new DataTable();
            _con.Open();
            _adapter.Fill(_dt);
            dataGridView1.DataSource = _dt;
        }
        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            openFileDialog1.ShowDialog();
        }
    }
}
