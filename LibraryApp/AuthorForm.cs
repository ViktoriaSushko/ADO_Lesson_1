using LibraryApp.Models;
namespace LibraryApp
{
    public partial class AuthorForm : Form
    {
        private Author author=null;
        public AuthorForm(Author author)
        {
            InitializeComponent();
            this.author = author;
            txtBoxName.Text = author.FirstName;
            txtBoxLastname.Text = author.LastName;
            if (author.DateofBirth > DateTimePicker.MinimumDateTime && author.DateofBirth < DateTimePicker.MaximumDateTime)
                dateTimeDateOfBirth.Value = author.DateofBirth;
            else
                dateTimeDateOfBirth.Value = DateTime.Now;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            author.FirstName = txtBoxName.Text;
            author.LastName = txtBoxLastname.Text;
            author.DateofBirth = dateTimeDateOfBirth.Value;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
