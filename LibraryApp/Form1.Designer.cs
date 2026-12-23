namespace LibraryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPageAuthors = new TabPage();
            btnSearch = new Button();
            btnDeleteAuthor = new Button();
            btnEditAuthor = new Button();
            btnAddAuthor = new Button();
            dataGridViewAuthors = new DataGridView();
            tabPageBooks = new TabPage();
            btnSerch = new Button();
            btnDeleteBook = new Button();
            btnEditBook = new Button();
            btnAddBook = new Button();
            dataGridViewBooks = new DataGridView();
            txtSearch = new TextBox();
            labelSearch = new Label();
            btnLoadData = new Button();
            listViewInfo = new ListView();
            tabControl1.SuspendLayout();
            tabPageAuthors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).BeginInit();
            tabPageBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageAuthors);
            tabControl1.Controls.Add(tabPageBooks);
            tabControl1.Location = new Point(-3, 62);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(858, 443);
            tabControl1.TabIndex = 0;
            // 
            // tabPageAuthors
            // 
            tabPageAuthors.Controls.Add(btnSearch);
            tabPageAuthors.Controls.Add(btnDeleteAuthor);
            tabPageAuthors.Controls.Add(btnEditAuthor);
            tabPageAuthors.Controls.Add(btnAddAuthor);
            tabPageAuthors.Controls.Add(dataGridViewAuthors);
            tabPageAuthors.Location = new Point(4, 29);
            tabPageAuthors.Name = "tabPageAuthors";
            tabPageAuthors.Padding = new Padding(3);
            tabPageAuthors.Size = new Size(850, 410);
            tabPageAuthors.TabIndex = 0;
            tabPageAuthors.Text = "Authors";
            tabPageAuthors.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(381, 369);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDeleteAuthor
            // 
            btnDeleteAuthor.Location = new Point(260, 369);
            btnDeleteAuthor.Name = "btnDeleteAuthor";
            btnDeleteAuthor.Size = new Size(94, 29);
            btnDeleteAuthor.TabIndex = 3;
            btnDeleteAuthor.Text = "Delete";
            btnDeleteAuthor.UseVisualStyleBackColor = true;
            btnDeleteAuthor.Click += btnDeleteAuthor_Click;
            // 
            // btnEditAuthor
            // 
            btnEditAuthor.Location = new Point(148, 369);
            btnEditAuthor.Name = "btnEditAuthor";
            btnEditAuthor.Size = new Size(94, 29);
            btnEditAuthor.TabIndex = 2;
            btnEditAuthor.Text = "Edit";
            btnEditAuthor.UseVisualStyleBackColor = true;
            btnEditAuthor.Click += btnEditAuthor_Click;
            // 
            // btnAddAuthor
            // 
            btnAddAuthor.Location = new Point(32, 369);
            btnAddAuthor.Name = "btnAddAuthor";
            btnAddAuthor.Size = new Size(94, 29);
            btnAddAuthor.TabIndex = 1;
            btnAddAuthor.Text = "Add";
            btnAddAuthor.UseVisualStyleBackColor = true;
            btnAddAuthor.Click += btnAddAuthor_Click;
            // 
            // dataGridViewAuthors
            // 
            dataGridViewAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAuthors.Location = new Point(11, 21);
            dataGridViewAuthors.Name = "dataGridViewAuthors";
            dataGridViewAuthors.RowHeadersWidth = 51;
            dataGridViewAuthors.Size = new Size(818, 330);
            dataGridViewAuthors.TabIndex = 0;
            // 
            // tabPageBooks
            // 
            tabPageBooks.Controls.Add(btnSerch);
            tabPageBooks.Controls.Add(btnDeleteBook);
            tabPageBooks.Controls.Add(btnEditBook);
            tabPageBooks.Controls.Add(btnAddBook);
            tabPageBooks.Controls.Add(dataGridViewBooks);
            tabPageBooks.Location = new Point(4, 29);
            tabPageBooks.Name = "tabPageBooks";
            tabPageBooks.Padding = new Padding(3);
            tabPageBooks.Size = new Size(850, 410);
            tabPageBooks.TabIndex = 1;
            tabPageBooks.Text = "Books";
            tabPageBooks.UseVisualStyleBackColor = true;
            // 
            // btnSerch
            // 
            btnSerch.Location = new Point(371, 376);
            btnSerch.Name = "btnSerch";
            btnSerch.Size = new Size(94, 29);
            btnSerch.TabIndex = 5;
            btnSerch.Text = "Search";
            btnSerch.UseVisualStyleBackColor = true;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.Location = new Point(248, 375);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(94, 29);
            btnDeleteBook.TabIndex = 4;
            btnDeleteBook.Text = "Delete";
            btnDeleteBook.UseVisualStyleBackColor = true;
            // 
            // btnEditBook
            // 
            btnEditBook.Location = new Point(127, 375);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(94, 29);
            btnEditBook.TabIndex = 3;
            btnEditBook.Text = "Edit";
            btnEditBook.UseVisualStyleBackColor = true;
            btnEditBook.Click += btnEditBook_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.Location = new Point(11, 375);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(94, 29);
            btnAddBook.TabIndex = 2;
            btnAddBook.Text = "Add";
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // dataGridViewBooks
            // 
            dataGridViewBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewBooks.Location = new Point(9, 8);
            dataGridViewBooks.Name = "dataGridViewBooks";
            dataGridViewBooks.RowHeadersWidth = 51;
            dataGridViewBooks.Size = new Size(835, 349);
            dataGridViewBooks.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(193, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(409, 27);
            txtSearch.TabIndex = 1;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Location = new Point(12, 15);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(146, 20);
            labelSearch.TabIndex = 2;
            labelSearch.Text = "Enter author or book";
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(715, -3);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(94, 78);
            btnLoadData.TabIndex = 3;
            btnLoadData.Text = "Load data";
            btnLoadData.UseVisualStyleBackColor = true;
            btnLoadData.Click += btnLoadData_Click;
            // 
            // listViewInfo
            // 
            listViewInfo.Location = new Point(861, 112);
            listViewInfo.Name = "listViewInfo";
            listViewInfo.Size = new Size(423, 330);
            listViewInfo.TabIndex = 4;
            listViewInfo.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1296, 508);
            Controls.Add(listViewInfo);
            Controls.Add(btnLoadData);
            Controls.Add(labelSearch);
            Controls.Add(txtSearch);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Library app";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPageAuthors.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).EndInit();
            tabPageBooks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPageAuthors;
        private DataGridView dataGridViewAuthors;
        private TabPage tabPageBooks;
        private Button btnSearch;
        private Button btnDeleteAuthor;
        private Button btnEditAuthor;
        private Button btnAddAuthor;
        private DataGridView dataGridViewBooks;
        private TextBox txtSearch;
        private Button btnSerch;
        private Button btnDeleteBook;
        private Button btnEditBook;
        private Button btnAddBook;
        private Label labelSearch;
        private Button btnLoadData;
        private ListView listViewInfo;
    }
}
