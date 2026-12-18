using Microsoft.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace LibraryApp
{
    public partial class Form1 : Form
    {
        //string connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BookLibrary;Integrated Security=True;";
        string connectionString = "";
        DataTable? dataTable = null;
        public Form1()
        {
            InitializeComponent();
          
        }

        private void btnLoadData_Click(object sender, EventArgs e)
        {
            UploadDB("select * from Authors", dataGridViewAuthors);
            UploadDB("select * from Books", dataGridViewBooks);
        }

        private void UploadDB(string query, DataGridView dataGridView)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataReader dataReader = null;
                try
                {
                    connection.Open();
                    dataTable = new DataTable();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        dataReader = command.ExecuteReader();
                        dataTable.Load(dataReader);
                        dataGridView.DataSource = dataTable;
                    }
                    ;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                }


            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
        }
    }
}
