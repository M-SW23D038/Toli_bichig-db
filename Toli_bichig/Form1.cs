using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using System.IO;

namespace Toli_bichig
{
    public partial class Form1 : Form
    {
        private string connectionString = "Data Source=C:\\dict\\toli.db;Version=3;";
        private string savedConnectionString = "Data Source=C:\\dict\\saved.db;Version=3;";

        // zasah bolon ustgah ugiin songogdson id
        private int selectedId = -1;
        public Form1()
        {
            InitializeComponent();
            connectionString = $"Data Source={GetDatabasePath("toli.db")};Version=3;";
            savedConnectionString = $"Data Source={GetDatabasePath("saved.db")};Version=3;";


            comboBox1.Items.AddRange(new string[] { "Бүгд", "Англи", "Монгол", "Орос" });
            comboBox1.SelectedIndex = 0;
            LoadData();
            LoadSavedData();
        }

        private string GetDatabasePath(string fileName)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string dataDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Toli");
            Directory.CreateDirectory(dataDir);

            string targetPath = Path.Combine(dataDir, fileName);
            string sourcePath = Path.Combine(appDir, fileName);

            if (!File.Exists(targetPath) && File.Exists(sourcePath))
            {
                File.Copy(sourcePath, targetPath);
            }

            return targetPath;
        }

        // words table-iig haruulah
        private void LoadData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM words;";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Өгөгдөл татахад алдаа гарлаа: " + ex.Message);
                }
            }
        }

        // saved.db датабаазаас хадгалсан үгсийг dataGridView2 рүү татаж харуулах
        private void LoadSavedData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(savedConnectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM saved_words;";
                    SQLiteDataAdapter da = new SQLiteDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView2.DataSource = dt; // Баруун талын хүснэгтийн нэр
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Хадгалсан өгөгдөл татахад алдаа гарлаа: " + ex.Message);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            comboBox1_SelectedIndexChanged(sender, e);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string keyword = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword) || keyword == "Хайх үг..")
                keyword = "";

            string lang = comboBox1.SelectedItem?.ToString() ?? "Бүгд";

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query;

                if (string.IsNullOrEmpty(keyword) && lang == "Бүгд")
                {
                    query = "SELECT * FROM words;";
                }
                else if (lang == "Англи")
                {
                    query = "SELECT * FROM words WHERE LOWER(eng) LIKE LOWER(@q);";
                }
                else if (lang == "Монгол")
                {
                    query = "SELECT * FROM words WHERE LOWER(mon) LIKE LOWER(@q);";
                }
                else if (lang == "Орос")
                {
                    query = "SELECT * FROM words WHERE LOWER(rus) LIKE LOWER(@q);";
                }
                else
                {
                    query = "SELECT * FROM words WHERE LOWER(eng) LIKE LOWER(@q) OR LOWER(mon) LIKE LOWER(@q) OR LOWER(rus) LIKE LOWER(@q);";
                }

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    if (query.Contains("@q"))
                        cmd.Parameters.AddWithValue("@q", "%" + keyword + "%");

                    SQLiteDataAdapter da = new SQLiteDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Англи болон Монгол үгээ оруулна уу!");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO words (eng, mon, rus) VALUES (@eng, @mon, @rus);";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@eng", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@mon", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@rus", textBox4.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Үг амжилттай нэмэгдлээ!");
                    LoadData();
                    btnClear_Click(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Нэмэхэд алдаа гарлаа: " + ex.Message);
                }
            }
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Эхлээд засах үгээ хүснэгтээс сонгоно уу!");
                return;
            }


            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE words SET eng = @eng, mon = @mon, rus = @rus WHERE id = @id;";

                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@eng", textBox2.Text);
                    cmd.Parameters.AddWithValue("@mon", textBox3.Text);
                    cmd.Parameters.AddWithValue("@rus", textBox4.Text);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Амжилттай засагдлаа!");
            LoadData();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Эхлээд устгах үгээ хүснэгтээс сонгоно уу!");
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Энэ үгийг устгах уу?", "Баталгаажуулалт", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();

                    // 1. Сонгосон үгийг устгах
                    string query = "DELETE FROM words WHERE id = @id;";
                    using (var cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Устгасан ID-аас хойших бүх мөрийн ID-г 1-ээр урагшлуулах
                    string shiftQuery = "UPDATE words SET id = id - 1 WHERE id > @id;";
                    using (var cmd = new SQLiteCommand(shiftQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.ExecuteNonQuery();
                    }

                    // 3. sqlite_sequence хүснэгт байвал тоолуурыг шинэчлэх
                    string checkSeq = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='sqlite_sequence';";
                    using (var checkCmd = new SQLiteCommand(checkSeq, conn))
                    {
                        long hasSeq = (long)checkCmd.ExecuteScalar();
                        if (hasSeq > 0)
                        {
                            string resetSeqQuery = "UPDATE sqlite_sequence SET seq = (SELECT IFNULL(MAX(id), 0) FROM words) WHERE name = 'words';";
                            using (var seqCmd = new SQLiteCommand(resetSeqQuery, conn))
                            {
                                seqCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                MessageBox.Show("Амжилттай устгагдлаа!");
                LoadData();

                selectedId = -1;
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {

            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            selectedId = -1;

            dataGridView1.ClearSelection();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. Хэрэглэгч хүснэгтээс ямар нэгэн мөр сонгосон эсэхийг шалгах
            if (selectedId == -1)
            {
                MessageBox.Show("Эхлээд хадгалах үгээ хүснэгтээс сонгоно уу!");
                return;
            }

            DataGridViewRow selectedRow = null;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["id"].Value != null && Convert.ToInt32(row.Cells["id"].Value) == selectedId)
                {
                    selectedRow = row;
                    break;
                }
            }

            if (selectedRow == null)
            {
                MessageBox.Show("Сонгогдсон мөр олдсонгүй!");
                return;
            }

            string engWord = selectedRow.Cells["eng"].Value.ToString();
            string monWord = selectedRow.Cells["mon"].Value.ToString();
            string rusWord = selectedRow.Cells["rus"].Value.ToString();



            using (var conn = new SQLiteConnection(savedConnectionString))
            {
                conn.Open();

                string insertQuery = "INSERT INTO saved_words (eng, mon, rus) VALUES (@eng, @mon, @rus);";

                using (var cmd = new SQLiteCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@eng", engWord);
                    cmd.Parameters.AddWithValue("@mon", monWord);
                    cmd.Parameters.AddWithValue("@rus", rusWord);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Сонгосон үг амжилттай хадгалагдлаа!");
            LoadSavedData();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["id"].Value);

            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string info =
    "Толь бичиг\n" +
    "Хувилбар: 1.0.0\n\n" +
    "Англи - Орос - Монгол толь бичиг.\n\n" +
    "Оюутны код: M.SW23D038\n" +
    "Оюутан: А.Одончимэг";

            MessageBox.Show(
                info,
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
