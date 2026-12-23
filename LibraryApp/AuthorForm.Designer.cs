namespace LibraryApp
{
    partial class AuthorForm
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
            txtBoxName = new TextBox();
            txtBoxLastname = new TextBox();
            dateTimeDateOfBirth = new DateTimePicker();
            btnOk = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 9);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 0;
            label1.Text = "Ім'я";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 73);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 1;
            label2.Text = "Прізвище";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 138);
            label3.Name = "label3";
            label3.Size = new Size(133, 20);
            label3.TabIndex = 2;
            label3.Text = "Дата народження";
            // 
            // txtBoxName
            // 
            txtBoxName.Location = new Point(35, 42);
            txtBoxName.Name = "txtBoxName";
            txtBoxName.Size = new Size(253, 27);
            txtBoxName.TabIndex = 3;
            // 
            // txtBoxLastname
            // 
            txtBoxLastname.Location = new Point(35, 108);
            txtBoxLastname.Name = "txtBoxLastname";
            txtBoxLastname.Size = new Size(253, 27);
            txtBoxLastname.TabIndex = 4;
            // 
            // dateTimeDateOfBirth
            // 
            dateTimeDateOfBirth.Location = new Point(38, 181);
            dateTimeDateOfBirth.Name = "dateTimeDateOfBirth";
            dateTimeDateOfBirth.Size = new Size(250, 27);
            dateTimeDateOfBirth.TabIndex = 5;
            // 
            // btnOk
            // 
            btnOk.Location = new Point(38, 265);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(94, 29);
            btnOk.TabIndex = 6;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = true;
            btnOk.Click += btnOk_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(194, 265);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 29);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AuthorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(348, 327);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(dateTimeDateOfBirth);
            Controls.Add(txtBoxLastname);
            Controls.Add(txtBoxName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AuthorForm";
            Text = "AuthorForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtBoxName;
        private TextBox txtBoxLastname;
        private DateTimePicker dateTimeDateOfBirth;
        private Button btnOk;
        private Button btnCancel;
    }
}