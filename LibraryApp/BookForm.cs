using LibraryApp.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace LibraryApp
{

    public partial class BookForm : Form
    {
        private readonly Book book;
        string connectionString;
        public BookForm(Book book)
        {
            InitializeComponent();
            this.book = book;
            txtBoxTitle.Text = book.Title;
            txtBoxPrice.Text = book.Price.ToString();
            if (book.PublishedDate > DateTimePicker.MinimumDateTime && book.PublishedDate < DateTimePicker.MaximumDateTime)
                dateTimePublish.Value = book.PublishedDate;
            else
                dateTimePublish.Value = DateTime.Now;
            comboBoxAuthor.SelectedValue = book.AuthorId;
            
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (comboBoxAuthor.SelectedIndex != -1)
            {
                book.Title = txtBoxTitle.Text;
                book.Price = decimal.Parse(txtBoxPrice.Text);
                book.PublishedDate = dateTimePublish.Value;
                book.AuthorId = (int)comboBoxAuthor.SelectedValue;
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Виберіть автора!");
            }
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                List<Author> authors = new List<Author>();
                connection.Open();
                string query = "select * from Authors";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Author author = new Author();
                            author.Id = reader.GetInt32(0);
                            author.FirstName = reader.GetString(1);
                            author.LastName = reader.GetString(2);
                            author.DateofBirth = reader.GetDateTime(3);
                            authors.Add(author);


                        }
                        comboBoxAuthor.DataSource = null;
                        comboBoxAuthor.DisplayMember = "Fullname";
                        comboBoxAuthor.ValueMember = "Id";
                        comboBoxAuthor.DataSource = authors;
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
