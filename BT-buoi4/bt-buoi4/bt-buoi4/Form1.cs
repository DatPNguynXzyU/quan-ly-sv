using System;
using System.Windows.Forms;

namespace bt_buoi4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            cboKhoa.Items.Add("QTKD");
            cboKhoa.Items.Add("CNTT");
            cboKhoa.Items.Add("NNA");
            cboKhoa.SelectedIndex = 0;
            radNu.Checked = true;      
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "mssv";
            dataGridView1.Columns[1].Name = "ho ten";
            dataGridView1.Columns[2].Name = "gender";
            dataGridView1.Columns[3].Name = "diem tb";
            dataGridView1.Columns[4].Name = "Khoa";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            CapNhatThongKe();
        }
        private int TimDongTheoMSSV(string mssv)
        {
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (dataGridView1.Rows[i].Cells[0].Value != null &&
                    dataGridView1.Rows[i].Cells[0].Value.ToString() == mssv)
                {
                    return i;
                }
            }
            return -1;
        }
        private void btnThemSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtDiemTB.Text))
            {
                MessageBox.Show("Chua nhap du tt");
                return;
            }

            if (!float.TryParse(txtDiemTB.Text, out float diem))
            {
                MessageBox.Show("Diem k hop le");
                return;
            }

            string mssv = txtMSSV.Text.Trim();
            string hoten = txtHoTen.Text.Trim();
            string gioitinh = radNu.Checked ? "Nu" : "Nam";
            string khoa = cboKhoa.Text;

            int dong = TimDongTheoMSSV(mssv);
            if (dong == -1) 
            {
                dataGridView1.Rows.Add(mssv, hoten, gioitinh, diem, khoa);
                MessageBox.Show("da them thanh cong");
            }
            else
            {
                dataGridView1.Rows[dong].Cells[1].Value = hoten;
                dataGridView1.Rows[dong].Cells[2].Value = gioitinh;
                dataGridView1.Rows[dong].Cells[3].Value = diem;
                dataGridView1.Rows[dong].Cells[4].Value = khoa;
                MessageBox.Show("update thanh cong");
            }

            CapNhatThongKe();
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            string mssv = txtMSSV.Text.Trim();
            int dong = TimDongTheoMSSV(mssv);

            if (dong == -1)
            {
                MessageBox.Show("ko tim thay sv");
                return;
            }

            DialogResult result = MessageBox.Show("Xoa sv?",
                                                  "confirm",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                dataGridView1.Rows.RemoveAt(dong);
                MessageBox.Show("Xoa sv thanh cong");
                CapNhatThongKe();
            }
        }
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0) return;

            DataGridViewRow row = dataGridView1.CurrentRow;
            if (row.Cells[0].Value == null) return;

            txtMSSV.Text = row.Cells[0].Value.ToString();
            txtHoTen.Text = row.Cells[1].Value.ToString();

            string gioitinh = row.Cells[2].Value.ToString();
            if (gioitinh == "Nam") radNam.Checked = true;
            else radNu.Checked = true;

            txtDiemTB.Text = row.Cells[3].Value.ToString();
            cboKhoa.Text = row.Cells[4].Value.ToString();
        }

        private void CapNhatThongKe()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    if (row.Cells[2].Value.ToString() == "Nam") nam++;
                    if (row.Cells[2].Value.ToString() == "Nu") nu++;
                }
            }

            lblTongNam.Text = nam.ToString();
            lblTongNu.Text = nu.ToString();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
