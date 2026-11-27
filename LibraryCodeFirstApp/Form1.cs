using System;
using System.Data.Entity; // Include üçün vacibdir
using System.Linq;
using System.Windows.Forms;

namespace LibraryCodeFirstApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.AllowUserToAddRows = false;

            dgvActiveLoans.ReadOnly = true;
            dgvActiveLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActiveLoans.AllowUserToAddRows = false;

            LoadAllData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvBooks.ReadOnly = true;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.AllowUserToAddRows = false;

            dgvActiveLoans.ReadOnly = true;
            dgvActiveLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActiveLoans.AllowUserToAddRows = false;

            LoadAllData();
        }

        private void LoadAllData()
        {
            using (var db = new LibraryContext())
            {
                // 1. Müəlliflər ComboBox-u
                cmbAuthor.DisplayMember = "FullName";
                cmbAuthor.ValueMember = "AuthorId";
                cmbAuthor.DataSource = db.Authors.ToList();

                // 2. Kitabların müəllif adı ilə siyahısı (Include ilə)
                var booksList = db.Books
                    .Include(b => b.Author)
                    .ToList();

                dgvBooks.DataSource = booksList.Select(b => new
                {
                    b.BookId,
                    Kitab = b.Title,
                    Muellif = b.Author.FullName,
                    Qiymet = b.Price
                }).ToList();

                if (dgvBooks.Columns["BookId"] != null)
                    dgvBooks.Columns["BookId"].Visible = false;

                // İcarə üçün ComboBox-lar
                cmbLoanBook.DisplayMember = "Title";
                cmbLoanBook.ValueMember = "BookId";
                cmbLoanBook.DataSource = booksList;

                cmbLoanMember.DisplayMember = "FullName";
                cmbLoanMember.ValueMember = "MemberId";
                cmbLoanMember.DataSource = db.Members.ToList();

                // 3. Hələ qaytarılmamış kitabların siyahısı (ReturnDate == null)
                var activeLoans = db.Loans
                    .Include(l => l.Book)
                    .Include(l => l.Member)
                    .Where(l => l.ReturnDate == null)
                    .Select(l => new
                    {
                        l.LoanId,
                        Kitab = l.Book.Title,
                        Uzv = l.Member.FullName,
                        VerilmeTarixi = l.LoanDate
                    })
                    .ToList();

                dgvActiveLoans.DataSource = activeLoans;

                if (dgvActiveLoans.Columns["LoanId"] != null)
                    dgvActiveLoans.Columns["LoanId"].Visible = false;
            }
        }

        // Kitab əlavə etmə
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || !decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Kitabın adını və qiymətini düzgün daxil edin!");
                return;
            }

            using (var db = new LibraryContext())
            {
                db.Books.Add(new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Price = price,
                    AuthorId = (int)cmbAuthor.SelectedValue
                });
                db.SaveChanges();
            }

            txtTitle.Clear();
            txtPrice.Clear();
            LoadAllData();
            MessageBox.Show("Yeni kitab əlavə olundu!");
        }

        // İcarəyə vermə (Loan əlavə etmə)
        private void btnGiveLoan_Click(object sender, EventArgs e)
        {
            if (cmbLoanBook.SelectedValue == null || cmbLoanMember.SelectedValue == null)
                return;

            using (var db = new LibraryContext())
            {
                db.Loans.Add(new Loan
                {
                    BookId = (int)cmbLoanBook.SelectedValue,
                    MemberId = (int)cmbLoanMember.SelectedValue,
                    LoanDate = DateTime.Now,
                    ReturnDate = null
                });
                db.SaveChanges();
            }

            LoadAllData();
            MessageBox.Show("Kitab icarəyə verildi!");
        }

        // Kitabı qaytarma (ReturnDate-i yeniləmə)
        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            if (dgvActiveLoans.CurrentRow == null)
            {
                MessageBox.Show("Qaytarmaq üçün aktiv icarə siyahısından bir sətir seçin!");
                return;
            }

            int loanId = Convert.ToInt32(dgvActiveLoans.CurrentRow.Cells["LoanId"].Value);

            using (var db = new LibraryContext())
            {
                var loan = db.Loans.Find(loanId);
                if (loan != null)
                {
                    loan.ReturnDate = DateTime.Now;
                    db.SaveChanges();
                }
            }

            LoadAllData();
            MessageBox.Show("Kitab qaytarıldı!");
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            
        }
    }
}