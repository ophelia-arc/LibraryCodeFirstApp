namespace LibraryCodeFirstApp
{
    partial class Form1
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
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.cmbAuthor = new System.Windows.Forms.ComboBox();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.cmbLoanBook = new System.Windows.Forms.ComboBox();
            this.cmbLoanMember = new System.Windows.Forms.ComboBox();
            this.btnGiveLoan = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
            this.btnReturnBook = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTitle
            // 
            this.txtTitle.Location = new System.Drawing.Point(12, 12);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(121, 20);
            this.txtTitle.TabIndex = 0;
            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(12, 38);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(121, 20);
            this.txtPrice.TabIndex = 1;
            // 
            // cmbAuthor
            // 
            this.cmbAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAuthor.FormattingEnabled = true;
            this.cmbAuthor.Location = new System.Drawing.Point(12, 64);
            this.cmbAuthor.Name = "cmbAuthor";
            this.cmbAuthor.Size = new System.Drawing.Size(121, 21);
            this.cmbAuthor.TabIndex = 2;
            // 
            // btnAddBook
            // 
            this.btnAddBook.Location = new System.Drawing.Point(38, 101);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(95, 23);
            this.btnAddBook.TabIndex = 3;
            this.btnAddBook.Text = "Kitab əlavə et";
            this.btnAddBook.UseVisualStyleBackColor = true;
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);
            // 
            // cmbLoanBook
            // 
            this.cmbLoanBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanBook.FormattingEnabled = true;
            this.cmbLoanBook.Location = new System.Drawing.Point(166, 11);
            this.cmbLoanBook.Name = "cmbLoanBook";
            this.cmbLoanBook.Size = new System.Drawing.Size(121, 21);
            this.cmbLoanBook.TabIndex = 4;
            // 
            // cmbLoanMember
            // 
            this.cmbLoanMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanMember.FormattingEnabled = true;
            this.cmbLoanMember.Location = new System.Drawing.Point(166, 38);
            this.cmbLoanMember.Name = "cmbLoanMember";
            this.cmbLoanMember.Size = new System.Drawing.Size(121, 21);
            this.cmbLoanMember.TabIndex = 5;
            // 
            // btnGiveLoan
            // 
            this.btnGiveLoan.Location = new System.Drawing.Point(181, 101);
            this.btnGiveLoan.Name = "btnGiveLoan";
            this.btnGiveLoan.Size = new System.Drawing.Size(121, 23);
            this.btnGiveLoan.TabIndex = 6;
            this.btnGiveLoan.Text = "İcarəyə ver";
            this.btnGiveLoan.UseVisualStyleBackColor = true;
            this.btnGiveLoan.Click += new System.EventHandler(this.btnGiveLoan_Click);
            // 
            // dgvBooks
            // 
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBooks.Location = new System.Drawing.Point(308, 11);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.Size = new System.Drawing.Size(329, 299);
            this.dgvBooks.TabIndex = 7;
            // 
            // dgvActiveLoans
            // 
            this.dgvActiveLoans.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveLoans.Location = new System.Drawing.Point(643, 11);
            this.dgvActiveLoans.Name = "dgvActiveLoans";
            this.dgvActiveLoans.Size = new System.Drawing.Size(329, 299);
            this.dgvActiveLoans.TabIndex = 8;
            // 
            // btnReturnBook
            // 
            this.btnReturnBook.Location = new System.Drawing.Point(181, 130);
            this.btnReturnBook.Name = "btnReturnBook";
            this.btnReturnBook.Size = new System.Drawing.Size(121, 23);
            this.btnReturnBook.TabIndex = 9;
            this.btnReturnBook.Text = "Seçilmiş kitabı qaytar";
            this.btnReturnBook.UseVisualStyleBackColor = true;
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1006, 343);
            this.Controls.Add(this.btnReturnBook);
            this.Controls.Add(this.dgvActiveLoans);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.btnGiveLoan);
            this.Controls.Add(this.cmbLoanMember);
            this.Controls.Add(this.cmbLoanBook);
            this.Controls.Add(this.btnAddBook);
            this.Controls.Add(this.cmbAuthor);
            this.Controls.Add(this.txtPrice);
            this.Controls.Add(this.txtTitle);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.ComboBox cmbAuthor;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.ComboBox cmbLoanBook;
        private System.Windows.Forms.ComboBox cmbLoanMember;
        private System.Windows.Forms.Button btnGiveLoan;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.DataGridView dgvActiveLoans;
        private System.Windows.Forms.Button btnReturnBook;
    }
}

