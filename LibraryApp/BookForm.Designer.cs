namespace LibraryApp
{
    partial class BookForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtBoxTitle = new TextBox();
            txtBoxPrice = new TextBox();
            dateTimePublish = new DateTimePicker();
            comboBoxAuthor = new ComboBox();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 22);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Назва книги:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 77);
            label2.Name = "label2";
            label2.Size = new Size(69, 20);
            label2.TabIndex = 1;
            label2.Text = "Вартість:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 141);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата видання:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(23, 200);
            label4.Name = "label4";
            label4.Size = new Size(54, 20);
            label4.TabIndex = 3;
            label4.Text = "Автор:";
            // 
            // txtBoxTitle
            // 
            txtBoxTitle.Location = new Point(29, 47);
            txtBoxTitle.Name = "txtBoxTitle";
            txtBoxTitle.Size = new Size(250, 27);
            txtBoxTitle.TabIndex = 4;
            // 
            // txtBoxPrice
            // 
            txtBoxPrice.Location = new Point(29, 111);
            txtBoxPrice.Name = "txtBoxPrice";
            txtBoxPrice.Size = new Size(250, 27);
            txtBoxPrice.TabIndex = 5;
            // 
            // dateTimePublish
            // 
            dateTimePublish.Location = new Point(29, 170);
            dateTimePublish.Name = "dateTimePublish";
            dateTimePublish.Size = new Size(250, 27);
            dateTimePublish.TabIndex = 6;
            // 
            // comboBoxAuthor
            // 
            comboBoxAuthor.FormattingEnabled = true;
            comboBoxAuthor.Location = new Point(31, 236);
            comboBoxAuthor.Name = "comboBoxAuthor";
            comboBoxAuthor.Size = new Size(248, 28);
            comboBoxAuthor.TabIndex = 7;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(32, 345);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 8;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(185, 345);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // BookForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 397);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(comboBoxAuthor);
            Controls.Add(dateTimePublish);
            Controls.Add(txtBoxPrice);
            Controls.Add(txtBoxTitle);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "BookForm";
            Text = "BookForm";
            Load += BookForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtBoxTitle;
        private TextBox txtBoxPrice;
        private DateTimePicker dateTimePublish;
        private ComboBox comboBoxAuthor;
        private Button btnOk;
        private Button btnCancel;
    }
}