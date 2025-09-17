using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Imaging;
using System.Data.SqlClient;
using System.IO;

namespace UploadFilePDFImage
{
    public partial class Form1 : Form
    {
        private string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentDB;Integrated Security=True";

        private string selectedFilePath = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void dataGridDocs_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int fileId = Convert.ToInt32(dataGridDocs.Rows[e.RowIndex].Cells["id_file"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = "SELECT name_file, type_file, data_file FROM tblFiles WHERE id_file = @id";
                    using (SqlCommand command = new SqlCommand(sql, conn))
                    {
                        command.Parameters.AddWithValue("@id", fileId);
                        conn.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fileName = reader["name_file"].ToString();
                                string fileType = reader["type_file"].ToString();
                                byte[] fileData = (byte[])reader["data_file"];

                                // สร้างไฟล์ temp ไว้เปิด
                                string tempPath = Path.Combine(Path.GetTempPath(), fileName + "." + fileType);
                                File.WriteAllBytes(tempPath, fileData);

                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
                                {
                                    FileName = tempPath,
                                    UseShellExecute = true
                                });

                            }
                        }
                        conn.Close();
                    }
                }
            }
        }

        private void btn_Browse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "All Supported Files|*.jpg; *.jpeg; *.png; *.bmp; *.pdf";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedFilePath = openFileDialog.FileName;
                    //textFilePath.Text = selectedFilePath;
                    string fileName = Path.GetFileName(selectedFilePath);
                    //Image => PictureBox
                    if (fileName == ".jpg" || fileName == ".jpeg" || fileName == ".png" || fileName == ".bmp")
                    {
                        pictureBox1.Image = Image.FromFile(selectedFilePath);
                    }
                    else if (fileName == ".pdf")
                    {
                        pictureBox1.Image = null;
                        MessageBox.Show("เลือกไฟล์ PDF เรียบร้อยแล้ว (ไม่สามารถแสดงใน PictureBox ได้)");
                    }
                }
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("กรุณาเลือกไฟล์ก่อนบันทึก");
                return;
            }
            byte[] fileData = File.ReadAllBytes(selectedFilePath);
            string fileName = textFilePath.Text;
            string fileType = Path.GetExtension(selectedFilePath).ToLower().TrimStart('.');

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "INSERT INTO tblFiles (name_file, type_file, data_file) VALUES (@name, @type, @data)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                {
                    cmd.Parameters.AddWithValue("@name", fileName);
                    cmd.Parameters.AddWithValue("@type", fileType);
                    cmd.Parameters.AddWithValue("@data", fileData);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }
                MessageBox.Show("ไฟล์ถูกบันทึกลงฐานข้อมูลเรียบร้อยแล้ว");
                LoadData();
            }
        }
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT id_file, name_file, type_file, uploaded_at FROM tblFiles ORDER BY id_file ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridDocs.DataSource = dt;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
