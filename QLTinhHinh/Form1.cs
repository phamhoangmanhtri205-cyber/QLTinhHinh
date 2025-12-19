using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace QLTinhHinh
{
    public partial class Form1 : Form
    {
        private BindingList<DiaPhuong> masterList;   // all data
        private BindingList<DiaPhuong> viewList;     // current view bound to dgv
        private bool sortDescending = true;
        private bool isFiltered = false;

        public Form1()
        {
            InitializeComponent();

            // prepare runtime behavior
            this.Load += Form1_Load;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
            dgvCovid.SelectionChanged += dgvCovid_SelectionChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialize combo box values
            if (cboTrangthai.Items.Count == 0)
            {
                cboTrangthai.Items.AddRange(new object[]
                {
                    "Bình thường",
                    "Cách ly xã hội",
                    "Khóa chặt đông cứng"
                });
            }

            // Prepare data lists
            masterList = new BindingList<DiaPhuong>();
            viewList = new BindingList<DiaPhuong>();

            // Sample data (same as screenshots)
            masterList.Add(new DiaPhuong("BDU", "Bình Dương", 521, "Bình thường"));
            masterList.Add(new DiaPhuong("DAK", "ĐắkLắk", 254, "Cách ly xã hội"));
            masterList.Add(new DiaPhuong("DON", "Đồng Nai", 499, "Khóa chặt đông cứng"));
            masterList.Add(new DiaPhuong("HNO", "Hà Nội", 0, "Bình thường"));
            masterList.Add(new DiaPhuong("SGN", "Tp. HCM", 1140, "Bình thường"));

            // Bind view to grid
            CopyMasterToView();
            dgvCovid.DataSource = viewList;

            // Make sure existing columns map to properties
            if (dgvCovid.Columns.Count >= 4)
            {
                dgvCovid.Columns[0].DataPropertyName = nameof(DiaPhuong.MDP);
                dgvCovid.Columns[1].DataPropertyName = nameof(DiaPhuong.TenDP);
                dgvCovid.Columns[2].DataPropertyName = nameof(DiaPhuong.CaNhiem);
                dgvCovid.Columns[3].DataPropertyName = nameof(DiaPhuong.TrangThai);
            }

            ClearInputs();
        }

        // Copy masterList -> viewList (used after changes or to reset filter)
        private void CopyMasterToView()
        {
            viewList.Clear();
            foreach (var item in masterList)
                viewList.Add(item);
        }

        private void txtMadiaphuong_TextChanged(object sender, EventArgs e) { }
        private void txtTendiaphuong_TextChanged(object sender, EventArgs e) { }
        private void txtSocanhiemmoi_TextChanged(object sender, EventArgs e) { }
        private void cboTrangthai_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var ma = (txtMadiaphuong.Text ?? "").Trim();
            var ten = (txtTendiaphuong.Text ?? "").Trim();
            var socaText = (txtSocanhiemmoi.Text ?? "").Trim();
            var trangthai = (cboTrangthai.SelectedItem ?? "").ToString();

            // Validation
            if (string.IsNullOrEmpty(ma) || string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(socaText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (ma.Length != 3)
            {
                MessageBox.Show("Mã ĐP phải là 3 ký tự.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadiaphuong.Focus();
                return;
            }
            if (!int.TryParse(socaText, out int soca) || soca < 0)
            {
                MessageBox.Show("Số ca nhiễm mới phải là số nguyên >= 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSocanhiemmoi.Focus();
                return;
            }
            if (string.IsNullOrEmpty(trangthai))
            {
                MessageBox.Show("Vui lòng chọn trạng thái.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTrangthai.Focus();
                return;
            }

            // Unique MDP check
            if (masterList.Any(d => string.Equals(d.MDP, ma, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã địa phương đã tồn tại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadiaphuong.Focus();
                return;
            }

            // Add to master and update view
            var newItem = new DiaPhuong(ma, ten, soca, trangthai);
            masterList.Add(newItem);
            if (!isFiltered)
            {
                viewList.Add(newItem);
            }
            else
            {
                // if currently filtered and new item matches filter criteria, add to view
                if (!string.Equals(trangthai, "Bình thường", StringComparison.OrdinalIgnoreCase))
                    viewList.Add(newItem);
            }

            MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
        }

        private void btnCapnhat_Click(object sender, EventArgs e)
        {
            if (dgvCovid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = dgvCovid.SelectedRows[0].DataBoundItem as DiaPhuong;
            if (selected == null)
            {
                MessageBox.Show("Không thể xác định bản ghi được chọn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var newMa = (txtMadiaphuong.Text ?? "").Trim();
            var newTen = (txtTendiaphuong.Text ?? "").Trim();
            var socaText = (txtSocanhiemmoi.Text ?? "").Trim();
            var newTT = (cboTrangthai.SelectedItem ?? "").ToString();

            if (string.IsNullOrEmpty(newMa) || string.IsNullOrEmpty(newTen) || string.IsNullOrEmpty(socaText))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(socaText, out int newSoca) || newSoca < 0)
            {
                MessageBox.Show("Số ca nhiễm mới phải là số nguyên >= 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If MDP changed, ensure uniqueness
            if (!string.Equals(selected.MDP, newMa, StringComparison.OrdinalIgnoreCase)
                && masterList.Any(d => string.Equals(d.MDP, newMa, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã địa phương mới xung đột với bản ghi khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMadiaphuong.Focus();
                return;
            }

            // If trạng thái thay đổi, show confirmation
            if (!string.Equals(selected.TrangThai, newTT, StringComparison.Ordinal))
            {
                var msg = $"Địa phương có sự thay đổi về trạng thái từ {selected.TrangThai} -> {newTT}. Tiếp tục?";
                var res = MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res != DialogResult.Yes)
                    return;
            }

            // Apply update to masterList (selected is reference to object in lists)
            selected.MDP = newMa;
            selected.TenDP = newTen;
            selected.CaNhiem = newSoca;
            selected.TrangThai = newTT;

            dgvCovid.Refresh(); // ensure grid shows updated values
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
        }

        private void dgvCovid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // not used - selection is handled in SelectionChanged
        }

        private void grpThongTin_Enter(object sender, EventArgs e) { }

        private void dgvCovid_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCovid.SelectedRows.Count == 0)
            {
                ClearInputs();
                return;
            }

            var sel = dgvCovid.SelectedRows[0].DataBoundItem as DiaPhuong;
            if (sel == null)
            {
                ClearInputs();
                return;
            }

            txtMadiaphuong.Text = sel.MDP;
            txtTendiaphuong.Text = sel.TenDP;
            txtSocanhiemmoi.Text = sel.CaNhiem.ToString();
            cboTrangthai.SelectedItem = sel.TrangThai;
        }

        private void ClearInputs()
        {
            txtMadiaphuong.Text = string.Empty;
            txtTendiaphuong.Text = string.Empty;
            txtSocanhiemmoi.Text = "0";
            cboTrangthai.SelectedIndex = cboTrangthai.Items.Count > 0 ? 0 : -1;
            dgvCovid.ClearSelection();
        }

        // Keyboard handling and menu-like behavior
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                ToggleSortByCases();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F2)
            {
                ToggleFilterHighRisk();
                e.Handled = true;
            }
        }

        // 5.1 Sắp xếp theo số ca nhiễm: toggle desc/asc on each activation
        private void ToggleSortByCases()
        {
            List<DiaPhuong> ordered;
            if (sortDescending)
            {
                ordered = masterList.OrderByDescending(d => d.CaNhiem).ToList();
            }
            else
            {
                ordered = masterList.OrderBy(d => d.CaNhiem).ToList();
            }
            sortDescending = !sortDescending;

            // Apply to master and view (keep filter state)
            masterList = new BindingList<DiaPhuong>(ordered);
            if (!isFiltered)
            {
                viewList = new BindingList<DiaPhuong>(masterList.ToList());
            }
            else
            {
                var filtered = masterList.Where(d => !string.Equals(d.TrangThai, "Bình thường", StringComparison.OrdinalIgnoreCase)).ToList();
                viewList = new BindingList<DiaPhuong>(filtered);
            }

            dgvCovid.DataSource = viewList;
        }

        // 5.2 Lọc các địa phương nhóm nguy cơ (trạng thái != "Bình thường")
        private void ToggleFilterHighRisk()
        {
            if (!isFiltered)
            {
                var filtered = masterList.Where(d => !string.Equals(d.TrangThai, "Bình thường", StringComparison.OrdinalIgnoreCase)).ToList();
                viewList = new BindingList<DiaPhuong>(filtered);
                dgvCovid.DataSource = viewList;
                isFiltered = true;
            }
            else
            {
                // remove filter -> show all (current masterList ordering preserved)
                viewList = new BindingList<DiaPhuong>(masterList.ToList());
                dgvCovid.DataSource = viewList;
                isFiltered = false;
            }
        }

        // Simple model implementing change notification so DataGrid updates after edits
        private class DiaPhuong : INotifyPropertyChanged
        {
            private string _mdp;
            private string _ten;
            private int _canhiem;
            private string _trangthai;

            public string MDP
            {
                get => _mdp;
                set { if (_mdp != value) { _mdp = value; OnPropertyChanged(nameof(MDP)); } }
            }

            public string TenDP
            {
                get => _ten;
                set { if (_ten != value) { _ten = value; OnPropertyChanged(nameof(TenDP)); } }
            }

            public int CaNhiem
            {
                get => _canhiem;
                set { if (_canhiem != value) { _canhiem = value; OnPropertyChanged(nameof(CaNhiem)); } }
            }

            public string TrangThai
            {
                get => _trangthai;
                set { if (_trangthai != value) { _trangthai = value; OnPropertyChanged(nameof(TrangThai)); } }
            }

            public DiaPhuong() { }

            public DiaPhuong(string mdp, string ten, int ca, string tt)
            {
                _mdp = mdp;
                _ten = ten;
                _canhiem = ca;
                _trangthai = tt;
            }

            public event PropertyChangedEventHandler PropertyChanged;
            private void OnPropertyChanged(string propName)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
            }
        }
    }
}