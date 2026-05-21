using System;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace ProjectDB
{
    public partial class Form1 : Form
    {
        // أضيفي lblProjectAbout في هذا السطر
        TextBox txtId, txtP1, txtP2, txtP3, txtP4, txtSearch;
        Label lblId, lblP1, lblP2, lblP3, lblP4, lblProjectAbout; // التعديل هنا
        Label lblTotalBooks, lblTotalMembers, lblTotalVotes, lblMemberVotes, lblBookComments, lblExtraInfo;
        ComboBox comboTables;
        Button btnAdd, btnUpdate, btnDelete, btnSearch;
        DataGridView dgv;
       Label lblAboutButton; // هذا الذي ستضغطين عليه
Label lblProjectDisplay; // هذا الذي سيظهر فيه النص

        public Form1()
        {
            InitializeComponent();
            CreateUI();
            UpdateLabels();
            RefreshGrid();
        }

        private void CreateUI()
        {
            this.Text = "نظام إدارة المكتبة الذكي";
            this.Size = new Size(1000, 750);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- اختيار الجداول والبحث ---
            comboTables = new ComboBox { Location = new Point(130, 20), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            comboTables.Items.AddRange(new string[] { "members", "books", "meetings", "votes", "comments" });
            comboTables.SelectedIndex = 0;
            comboTables.SelectedIndexChanged += (s, e) => { UpdateLabels(); RefreshGrid(); };
            this.Controls.Add(new Label { Text = "الجدول الحالي:", Location = new Point(20, 22), AutoSize = true });
            this.Controls.Add(comboTables);

            txtSearch = new TextBox { Location = new Point(350, 20), Width = 150 };
            btnSearch = new Button { Text = "بحث بالاسم", Location = new Point(510, 18), Width = 100, BackColor = Color.LightSkyBlue };
            btnSearch.Click += (s, e) => {
                string table = comboTables.SelectedItem.ToString();
                if (table == "members" || table == "books" || table == "comments")
                {
                    DataTable results = DatabaseManager.SearchData(table, txtSearch.Text);
                    if (results != null) dgv.DataSource = results;
                }
                else MessageBox.Show("البحث متاح للأعضاء والكتب والتعليقات فقط.");
            };
            this.Controls.AddRange(new Control[] { txtSearch, btnSearch });

            // --- حقول الإدخال ---
            lblId = new Label { Location = new Point(20, 70), AutoSize = true };
            txtId = new TextBox { Location = new Point(180, 67), Width = 150 };
            lblP1 = new Label { Location = new Point(20, 105), AutoSize = true };
            txtP1 = new TextBox { Location = new Point(180, 102), Width = 300 };
            lblP2 = new Label { Location = new Point(20, 140), AutoSize = true };
            txtP2 = new TextBox { Location = new Point(180, 137), Width = 300 };
            lblP3 = new Label { Location = new Point(20, 175), AutoSize = true };
            txtP3 = new TextBox { Location = new Point(180, 172), Width = 300 };
            lblP4 = new Label { Location = new Point(20, 210), AutoSize = true };
            txtP4 = new TextBox { Location = new Point(180, 207), Width = 300 };
            this.Controls.AddRange(new Control[] { lblId, txtId, lblP1, txtP1, lblP2, txtP2, lblP3, txtP3, lblP4, txtP4 });

            // --- أزرار التحكم ---
            btnAdd = new Button { Text = "إضافة", Location = new Point(550, 65), Width = 140, Height = 40, BackColor = Color.LightGreen };
            btnAdd.Click += (s, e) => ExecuteAction("add");
            btnUpdate = new Button { Text = "تعديل", Location = new Point(550, 115), Width = 140, Height = 40, BackColor = Color.Khaki };
            btnUpdate.Click += (s, e) => ExecuteAction("update");
            btnDelete = new Button { Text = "حذف", Location = new Point(550, 165), Width = 140, Height = 40, BackColor = Color.LightPink };
            btnDelete.Click += (s, e) => ExecuteAction("delete");
            this.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete });

            // --- قسم "حول المشروع" (استدعاء الدالة عند الضغط) ---

            // 1. تعريف الزر (Label)
            lblAboutButton = new Label
            {
                Text = "حول المشروع ",
                Location = new Point(710, 220),
                Size = new Size(250, 35),
                BackColor = Color.LightSteelBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            // 2. تعريف لوحة العرض (Label)
            lblProjectDisplay = new Label
            {
                Location = new Point(710, 45),
                Width = 250,
                Height = 170,
                BackColor = Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Arial", 9, FontStyle.Regular),
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes,
                Visible = false // تكون مخفية في البداية
            };

            // 3. حدث الضغط لجلب البيانات من الدالة
            lblAboutButton.Click += (s, e) => {
                if (lblProjectDisplay.Visible)
                {
                    lblProjectDisplay.Visible = false;
                }
                else
                {
                    try
                    {
                        // استدعاء الدالة من أوراكل
                        string info = DatabaseManager.GetFunctionValueWithoutParam("get_project_info");
                        lblProjectDisplay.Text = info;
                        lblProjectDisplay.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("خطأ: " + ex.Message);
                    }
                }
            };

            this.Controls.Add(lblAboutButton);
            this.Controls.Add(lblProjectDisplay);

            // --- الجدول (DataGridView) ---
            dgv = new DataGridView { Location = new Point(20, 270), Width = 940, Height = 350, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            dgv.CellClick += Dgv_CellClick;
            this.Controls.Add(dgv);

            // --- الإحصائيات والمعلومات الإضافية ---
            lblTotalBooks = new Label { Location = new Point(650, 22), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            lblTotalMembers = new Label { Location = new Point(760, 22), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            lblTotalVotes = new Label { Location = new Point(870, 22), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold) };
            lblMemberVotes = new Label { Location = new Point(550, 220), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.Blue, Visible = false };
            lblBookComments = new Label { Location = new Point(550, 220), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Bold), ForeColor = Color.DarkGreen, Visible = false };
            lblExtraInfo = new Label { Location = new Point(20, 630), AutoSize = true, Font = new Font("Arial", 10, FontStyle.Italic), ForeColor = Color.Purple };

            this.Controls.AddRange(new Control[] { lblTotalBooks, lblTotalMembers, lblTotalVotes, lblMemberVotes, lblBookComments, lblExtraInfo });
        }

        private void UpdateLabels()
        {
            string table = comboTables.SelectedItem.ToString().ToLower();

            // إعدادات عامة لكل الجداول
            btnUpdate.Enabled = true;
            lblMemberVotes.Visible = lblBookComments.Visible = false;
            lblExtraInfo.Text = "";

            // تفريغ كافة التكست بوكس
            txtId.Clear(); txtP1.Clear(); txtP2.Clear(); txtP3.Clear(); txtP4.Clear();

            // إخفاء الحقول الإضافية افتراضياً (سيتم تفعيل ما نحتاجه فقط في الشروط)
            lblP1.Visible = txtP1.Visible = false;
            lblP2.Visible = txtP2.Visible = false;
            lblP3.Visible = txtP3.Visible = false;
            lblP4.Visible = txtP4.Visible = false;

            txtP1.ReadOnly = txtP2.ReadOnly = txtP3.ReadOnly = false;

            if (table == "members")
            {
                lblId.Text = "Member ID:";

                lblP1.Text = "Name:";
                lblP1.Visible = txtP1.Visible = true;

                lblP2.Text = "Email:";
                lblP2.Visible = txtP2.Visible = true;

                // هنا تم إلغاء السعر وأي ليبل ثالث (المجموع 3 حقول مع الـ ID)
            }
            else if (table == "books")
            {
                // الحقل الأساسي: رقم الكتاب
                lblId.Text = "Book ID (Number):";
                lblId.Visible = txtId.Visible = true;

                // الحقل الأول: عنوان الكتاب
                lblP1.Text = "Title:";
                lblP1.Visible = txtP1.Visible = true;

                // الحقل الثاني: المؤلف
                lblP2.Text = "Author:";
                lblP2.Visible = txtP2.Visible = true;

                // الحقل الثالث: رقم العضو الذي اقترح الكتاب (الربط مع جدول Members)
                lblP3.Text = "Suggested By (Member ID):";
                lblP3.Visible = txtP3.Visible = true;

                // الحقل الرابع: عادة لا نحتاجه في جدول الكتب، لذا نخفيه
                lblP4.Visible = txtP4.Visible = false;

                // ملاحظة تقنية: تأكد أنك تدخل رقم عضو موجود في جدول Members في خانة الـ Suggested By
                // لتجنب خطأ ORA-02291 الذي ظهر لك سابقاً.
            }
            else if (table == "votes")
            {
                btnUpdate.Enabled = false;
                lblId.Text = "Vote ID:";

                lblP1.Text = "Book ID:";
                lblP1.Visible = txtP1.Visible = true;

                lblP2.Text = "Member ID:";
                lblP2.Visible = txtP2.Visible = true;

                lblP3.Text = "Date:";
                lblP3.Visible = txtP3.Visible = true;
                txtP3.Text = "SYSDATE (آلي)";
                txtP3.ReadOnly = true;
            }
            else if (table == "meetings")
            {
                lblId.Text = "Meeting ID:";

                lblP1.Text = "Book_ID:";
                lblP1.Visible = txtP1.Visible = true;

                lblP2.Text = "Date:";
                lblP2.Visible = txtP2.Visible = true;

                lblP3.Text = "Place:";
                lblP3.Visible = txtP3.Visible = true;
            }
            else if (table == "comments")
            {
                // --- السطر المطلوب إضافته هنا ---
                btnUpdate.Enabled = false;

                // الترتيب الصحيح: p1=رقم العضو، p2=رقم الكتاب، p3=نص التعليق
                lblId.Text = "Comment ID:";

                lblP1.Text = "Member ID:";
                lblP1.Visible = txtP1.Visible = true;

                lblP2.Text = "Book ID:";
                lblP2.Visible = txtP2.Visible = true;

                lblP3.Text = "Content:";
                lblP3.Visible = txtP3.Visible = true;

                // إخفاء الحقل الرابع تماماً لضمان عدم وجود زوائد
                lblP4.Visible = txtP4.Visible = false;
            }
            // إظهار أو إخفاء أزرار البحث بناءً على الجدول
            bool canSearch = (table == "members" || table == "books" || table == "comments");
            txtSearch.Visible = btnSearch.Visible = canSearch;
        }

        private void ExecuteAction(string action)
        {
            try
            {
                string table = comboTables.SelectedItem.ToString().ToLower();
                if (action == "update" && table == "votes")
                {
                    MessageBox.Show("لا يسمح بتعديل سجلات التصويت بعد إدخالها.");
                    return;
                }

                if (string.IsNullOrEmpty(txtId.Text)) return;
                int id = int.Parse(txtId.Text);
                string res = "";

                if (action == "add")
                {
                    if (table == "votes")
                    {
                        int bookId = int.Parse(txtP1.Text);
                        int memberId = int.Parse(txtP2.Text);

                        // استدعاء دالة فحص التصويت السابقة
                        int alreadyVoted = DatabaseManager.CheckIfVoted(memberId, bookId);
                        if (alreadyVoted > 0)
                        {
                            MessageBox.Show("You cannot vote more than once for the same book", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        res = DatabaseManager.AddVoteWithSysdate(id, bookId, memberId);
                    }
                    else
                    {
                        if (table == "books")
                        {
                            // هنا نقوم بتبديل الأماكن: 
                            // نرسل فراغ للوصف (P3) 
                            // ونرسل القيمة التي كتبتها في خانة Suggested By (txtP3) لتكون هي البارامتر الرابع (P4)
                            res = DatabaseManager.AddRecord(table, id, txtP1.Text, txtP2.Text, "", txtP3.Text);
                        }
                        else
                        {
                            res = DatabaseManager.AddRecord(table, id, txtP1.Text, txtP2.Text, txtP3.Text, txtP4.Text);
                        }
                    }
                }
                else if (action == "update")
                {
                    if (dgv.CurrentCell == null) return;
                    string col = dgv.Columns[dgv.CurrentCell.ColumnIndex].Name.ToUpper();
                    res = DatabaseManager.UpdateRecord(table, id, col, "'" + txtP1.Text + "'");
                }
                else if (action == "delete")
                {
                    res = DatabaseManager.DeleteRecord(table, id);
                }

                string triggerMsg = DatabaseManager.GetDbmsOutput();
                MessageBox.Show(!string.IsNullOrEmpty(triggerMsg) ? triggerMsg : res, "نظام المكتبة");
                RefreshGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تأكد من صحة البيانات المدخلة: " + ex.Message);
            }
        }

        private void RefreshGrid()
        {
            dgv.DataSource = DatabaseManager.GetData(comboTables.SelectedItem.ToString());
            lblTotalBooks.Text = "الكتب: " + DatabaseManager.GetCounter("total_books");
            lblTotalMembers.Text = "الأعضاء: " + DatabaseManager.GetCounter("total_members");
            lblTotalVotes.Text = "الأصوات: " + DatabaseManager.GetCounter("total_votes");
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.CurrentRow != null)
            {
                string sid = dgv.CurrentRow.Cells[0].Value?.ToString();
                txtId.Text = sid;
                if (int.TryParse(sid, out int id))
                {
                    string table = comboTables.SelectedItem.ToString().ToLower();
                    lblExtraInfo.Text = "";

                    if (table == "members")
                    {
                        string joinDate = DatabaseManager.GetFunctionValue("get_member_join_date", id);
                        bool exists = DatabaseManager.CheckExistence(id);
                        lblExtraInfo.Text = $"تاريخ الانضمام: {joinDate} | حالة الحساب: {(exists ? "نشط" : "غير موجود")}";
                        lblMemberVotes.Text = $"إجمالي تصويتات العضو: {DatabaseManager.GetCounterWithParam("counters_pkg.votes_by_member", id)}";
                        lblMemberVotes.Visible = true;
                    }
                    else if (table == "books")
                    {
                        string author = DatabaseManager.GetFunctionValue("get_book_author", id);
                        string desc = DatabaseManager.GetFunctionValue("get_book_description", id);
                        lblExtraInfo.Text = $"المؤلف: {author} \nالوصف: {desc}";
                        lblBookComments.Text = $"تعليقات الكتاب: {DatabaseManager.GetCounterWithParam("counters_pkg.comments_by_book", id)}";
                        lblBookComments.Visible = true;
                    }
                }
            }
        }
    }
}