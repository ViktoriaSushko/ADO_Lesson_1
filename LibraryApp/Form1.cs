using LibraryApp.Models;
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
            UploadDB("select B.Id,B.Title,concat(A.LastName,' ', A.FirstName) as Auithor, B.PublishedDate, B.Price from Books B join Authors A on A.Id=B.AuthorId", dataGridViewBooks);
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
            UploadDB("select * from Authors", dataGridViewAuthors);
            UploadDB("select B.Id,B.Title,concat(A.LastName,' ', A.FirstName) as Author,B.AuthorId, B.PublishedDate, B.Price from Books B join Authors A on A.Id=B.AuthorId", dataGridViewBooks);
            dataGridViewBooks.Columns["AuthorId"].Visible = false;
        }

        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            Author author = new Author();
            AuthorForm authorForm = new AuthorForm(author);
            if (authorForm.ShowDialog() == DialogResult.OK)
            {
                AddAuthorToDB(author);
                UploadDB("select * from Authors", dataGridViewAuthors);
            }

        }

        private void AddAuthorToDB(Author author)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "insert into Authors(FirstName,LastName,DateOfBirth) values (@FirstName,@LastName,@DateOfBirth)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", author.FirstName);
                    command.Parameters.AddWithValue("@LastName", author.LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", author.DateofBirth);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Додано {count} рядків. Автора додано до БД!");
                }
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            Book book = new Book();
            BookForm bookForm = new BookForm(book);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                AddBookToDB(book);
                UploadDB("select B.Id,B.Title,concat(A.LastName,' ', A.FirstName) as Auithor,B.AuthorId, B.PublishedDate, B.Price from Books B join Authors A on A.Id=B.AuthorId", dataGridViewBooks);
                dataGridViewBooks.Columns["AuthorId"].Visible = false;
            }
        }

        private void AddBookToDB(Book book)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "insert into Books(Title,AuthorId,PublishedDate,Price) values (@Title,@AuthorId,@PublishedDate,@Price)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", book.Title);
                    command.Parameters.AddWithValue("@AuthorId", book.AuthorId);
                    command.Parameters.AddWithValue("@PublishedDate", book.PublishedDate);
                    command.Parameters.AddWithValue("@Price", book.Price);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Додано {count} рядків. Книга додана до БД!");
                }
            }
        }

        private void btnEditAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.Rows.Count == 0)
            {
                MessageBox.Show("Виберіть автора для редагування!");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewAuthors.SelectedRows[0];
            Author author = new Author();
            author.Id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            author.FirstName = selectedRow.Cells["FirstName"].Value.ToString();
            author.LastName = selectedRow.Cells["LastName"].Value.ToString();
            author.DateofBirth = Convert.ToDateTime(selectedRow.Cells["DateOfBirth"].Value);
            AuthorForm authorForm = new AuthorForm(author);
            if (authorForm.ShowDialog() == DialogResult.OK)
            {
                UpdateAuthorInDB(author);
                UploadDB("select * from Authors", dataGridViewAuthors);
            }
        }

        private void UpdateAuthorInDB(Author author)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "update Authors set FirstName=@FirstName,LastName=@LastName,DateOfBirth=@DateOfBirth where Id=@Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", author.FirstName);
                    command.Parameters.AddWithValue("@LastName", author.LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", author.DateofBirth);
                    command.Parameters.AddWithValue("@Id", author.Id);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків. Автор оновлений до БД!");
                }
            }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            if (dataGridViewAuthors.Rows.Count == 0)
            {
                MessageBox.Show("Виберіть автора для редагування!");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewAuthors.SelectedRows[0];
            int authorId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            var result = MessageBox.Show("Ви впевнені, що хочете видалити цього автора?", "Підтвердження видалення", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                DeleteAuthorFromDB(authorId);
                UploadDB("select * from Authors", dataGridViewAuthors);
                UploadDB("select B.Id,B.Title,concat(A.LastName,' ', A.FirstName) as Auithor, B.PublishedDate, B.Price from Books B join Authors A on A.Id=B.AuthorId", dataGridViewBooks);
            }
        }

        private void DeleteAuthorFromDB(int authorId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "delete Authors where Id=@Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@Id", authorId);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Видалено {count} рядків. Автор видалений з БД!");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(search))
            {
                MessageBox.Show("Введіть текс для пошуку!");
                return;
            }
            string query = $"select * from Authors where LastName like @search";
            SearchAuthorToListView(query, search);
        }

        private void SearchAuthorToListView(string query, string search)
        {
            listViewInfo.Items.Clear();
            listViewInfo.Columns.Clear();
            listViewInfo.View = View.Details;
            listViewInfo.FullRowSelect = true;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlDataReader dataReader = null;
                try
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@search", $"%{search}%");
                        dataReader = command.ExecuteReader();
                        int count = 0;
                        for (int i = 0; i < dataReader.FieldCount; i++)
                        {
                            if (dataReader.GetName(i) == "Id")
                                listViewInfo.Columns.Add(dataReader.GetName(i), 50);
                            else
                                listViewInfo.Columns.Add(dataReader.GetName(i), 100);
                        }
                        while (dataReader.Read())
                        {
                            ListViewItem item = new ListViewItem(dataReader[0].ToString());
                            for (int i = 1; i < dataReader.FieldCount; i++)
                            {
                                item.SubItems.Add(dataReader[i].ToString());
                            }
                            listViewInfo.Items.Add(item);
                            count++;
                        }
                        if (listViewInfo.Items.Count == 0)
                            MessageBox.Show("Ні чого не знайдено");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                }


            }
        }

        private void btnEditBook_Click(object sender, EventArgs e)
        {
            if (dataGridViewBooks.Rows.Count == 0)
            {
                MessageBox.Show("Виберіть книгу для редагування!");
                return;
            }
            DataGridViewRow selectedRow = dataGridViewBooks.SelectedRows[0];
            Book book = new Book();
            book.Id = Convert.ToInt32(selectedRow.Cells["Id"].Value);
            book.Title = selectedRow.Cells["Title"].Value.ToString();
            book.AuthorId= Convert.ToInt32(selectedRow.Cells["AuthorId"].Value);
            book.Price= Convert.ToDecimal(selectedRow.Cells["Price"].Value);
            book.PublishedDate = Convert.ToDateTime(selectedRow.Cells["PublishedDate"].Value);
            BookForm bookForm = new BookForm(book);
            if (bookForm.ShowDialog() == DialogResult.OK)
            {
                UpdateBookToDB(book);
                UploadDB("select B.Id,B.Title,concat(A.LastName,' ', A.FirstName) as Auithor,B.AuthorId, B.PublishedDate, B.Price from Books B join Authors A on A.Id=B.AuthorId", dataGridViewBooks);
                dataGridViewBooks.Columns["AuthorId"].Visible = false;
            }
        }

        private void UpdateBookToDB(Book book)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "update Books set Title=@Title,AuthorId=@AuthorId,PublishedDate=@PublishedDate,Price=@Price where Id=@Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Title", book.Title);
                    command.Parameters.AddWithValue("@AuthorId", book.AuthorId);
                    command.Parameters.AddWithValue("@PublishedDate", book.PublishedDate);
                    command.Parameters.AddWithValue("@Price", book.Price);
                    command.Parameters.AddWithValue("@Id", book.Id);
                    int count = command.ExecuteNonQuery();
                    MessageBox.Show($"Оновлено {count} рядків. Книга оновлена до БД!");
                }
            }
        }
    }
}