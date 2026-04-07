using System.Data;

namespace OTWD_2

{
	public partial class FormQLKhachSan : Form
	{
		public FormQLKhachSan()
		{
			InitializeComponent();
			try
			{
				var KHData = new QLKHService().GetData();
				KH_dataGridView.DataSource = KHData;
				KH_dataGridView.Columns["MaKH"].HeaderText = "Mã khách hàng";
				KH_dataGridView.Columns["HoTen"].HeaderText = "Tên khách hàng";
				KH_dataGridView.Columns["GioiTinh"].HeaderText = "Giới tính";
				KH_dataGridView.Columns["LoaiPhong"].HeaderText = "Loại phòng";
				KH_dataGridView.Columns["SoPhongThue"].HeaderText = "Số phòng cho thuê";
				//KH_dataGridView.Rows.Remove();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void KH_dataGridView_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
		{
			if (e.RowIndex >= 0) // check hợp lệ
			{
				var row = KH_dataGridView.Rows[e.RowIndex];

				// Ví dụ lấy dữ liệu
				string tenKH = row.Cells["HoTen"].Value?.ToString();
				string gioiTinh = row.Cells["GioiTinh"].Value?.ToString();
				string loaiPhong = row.Cells["LoaiPhong"].Value?.ToString();
				string soPhongThue = row.Cells["SoPhongThue"].Value?.ToString();
				// Gán lên textbox
				if (gioiTinh == "Nam")
				{
					Nam_radioButton.Checked = true;
				}
				else if (gioiTinh == "Nữ")
				{
					Nu_radioButton.Checked = true;
				}
				TenKhachHang_textBox.Text = tenKH;
				comboBox1.Text = loaiPhong;
				NumberRoom_textBox.Text = soPhongThue;
			}
		}

		private void Edit_button_Click(object sender, EventArgs e)
		{
			if (KH_dataGridView.CurrentRow != null)
			{
				var row = KH_dataGridView.CurrentRow;
				row.Cells["HoTen"].Value = TenKhachHang_textBox.Text;
				row.Cells["GioiTinh"].Value = Nam_radioButton.Checked ? "Nam" : "Nữ";
				row.Cells["LoaiPhong"].Value = comboBox1.Text;
				row.Cells["SoPhongThue"].Value = NumberRoom_textBox.Text;
				// Cập nhật vào database
				var dr = ((DataRowView)row.DataBoundItem).Row;
				new QLKHService().editData(dr);
			}
		}

		private void Search_button_Click(object sender, EventArgs e)
		{
			string textSearch = Ten_search_textBox.Text;
			if (string.IsNullOrEmpty(textSearch))
			{
				loadData();
				return;
			}
			KH_dataGridView.DataSource = null;
			KH_dataGridView.DataSource = new QLKHService().SearchData(textSearch);
			KH_dataGridView.Columns["MaKH"].HeaderText = "Mã khách hàng";
			KH_dataGridView.Columns["HoTen"].HeaderText = "Tên khách hàng";
			KH_dataGridView.Columns["GioiTinh"].HeaderText = "Giới tính";
			KH_dataGridView.Columns["LoaiPhong"].HeaderText = "Loại phòng";
			KH_dataGridView.Columns["SoPhongThue"].HeaderText = "Số phòng cho thuê";
		}

		private void loadData()
		{
			var KHData = new QLKHService().GetData();
			KH_dataGridView.DataSource = KHData;
			KH_dataGridView.Columns["MaKH"].HeaderText = "Mã khách hàng";
			KH_dataGridView.Columns["HoTen"].HeaderText = "Tên khách hàng";
			KH_dataGridView.Columns["GioiTinh"].HeaderText = "Giới tính";
			KH_dataGridView.Columns["LoaiPhong"].HeaderText = "Loại phòng";
			KH_dataGridView.Columns["SoPhongThue"].HeaderText = "Số phòng cho thuê";
		}

		private void Them_button_Click(object sender, EventArgs e)
		{
			var tenKH = TenKhachHang_textBox.Text;
			var gioiTinh = Nam_radioButton.Checked ? "Nam" : "Nữ";
			var loaiPhong = comboBox1.Text;
			var soPhong = NumberRoom_textBox.Text;
			int MaKH = KH_dataGridView.Rows.Count;
			new QLKHService().AddData(MaKH,tenKH, gioiTinh, loaiPhong, soPhong);
			loadData();
		}
	}
}