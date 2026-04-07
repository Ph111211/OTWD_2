namespace OTWD_2
{
	partial class FormQLKhachSan
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			TenKhachHang_label = new Label();
			GioiTinh_label = new Label();
			LoaiPhong_label = new Label();
			NumberRoom_label = new Label();
			TenKhachHang_textBox = new TextBox();
			NumberRoom_textBox = new TextBox();
			Ten_search_textBox = new TextBox();
			Nam_radioButton = new RadioButton();
			Nu_radioButton = new RadioButton();
			comboBox1 = new ComboBox();
			Search_button = new Button();
			Ten_label = new Label();
			Them_button = new Button();
			Delete_button = new Button();
			Edit_button = new Button();
			KH_dataGridView = new DataGridView();
			((System.ComponentModel.ISupportInitialize)KH_dataGridView).BeginInit();
			SuspendLayout();
			// 
			// TenKhachHang_label
			// 
			TenKhachHang_label.AutoSize = true;
			TenKhachHang_label.Location = new Point(31, 18);
			TenKhachHang_label.Name = "TenKhachHang_label";
			TenKhachHang_label.Size = new Size(111, 20);
			TenKhachHang_label.TabIndex = 0;
			TenKhachHang_label.Text = "Tên khách hàng";
			// 
			// GioiTinh_label
			// 
			GioiTinh_label.AutoSize = true;
			GioiTinh_label.Location = new Point(31, 55);
			GioiTinh_label.Name = "GioiTinh_label";
			GioiTinh_label.Size = new Size(65, 20);
			GioiTinh_label.TabIndex = 1;
			GioiTinh_label.Text = "Giới tính";
			// 
			// LoaiPhong_label
			// 
			LoaiPhong_label.AutoSize = true;
			LoaiPhong_label.Location = new Point(31, 100);
			LoaiPhong_label.Name = "LoaiPhong_label";
			LoaiPhong_label.Size = new Size(84, 20);
			LoaiPhong_label.TabIndex = 2;
			LoaiPhong_label.Text = "Loại phòng";
			// 
			// NumberRoom_label
			// 
			NumberRoom_label.AutoSize = true;
			NumberRoom_label.Location = new Point(31, 152);
			NumberRoom_label.Name = "NumberRoom_label";
			NumberRoom_label.Size = new Size(106, 20);
			NumberRoom_label.TabIndex = 3;
			NumberRoom_label.Text = "Số phòng thuê";
			// 
			// TenKhachHang_textBox
			// 
			TenKhachHang_textBox.Location = new Point(182, 18);
			TenKhachHang_textBox.Name = "TenKhachHang_textBox";
			TenKhachHang_textBox.Size = new Size(153, 27);
			TenKhachHang_textBox.TabIndex = 4;
			// 
			// NumberRoom_textBox
			// 
			NumberRoom_textBox.Location = new Point(182, 145);
			NumberRoom_textBox.Name = "NumberRoom_textBox";
			NumberRoom_textBox.Size = new Size(153, 27);
			NumberRoom_textBox.TabIndex = 8;
			// 
			// Ten_search_textBox
			// 
			Ten_search_textBox.Location = new Point(613, 18);
			Ten_search_textBox.Name = "Ten_search_textBox";
			Ten_search_textBox.Size = new Size(153, 27);
			Ten_search_textBox.TabIndex = 9;
			// 
			// Nam_radioButton
			// 
			Nam_radioButton.AutoSize = true;
			Nam_radioButton.Location = new Point(182, 55);
			Nam_radioButton.Name = "Nam_radioButton";
			Nam_radioButton.Size = new Size(62, 24);
			Nam_radioButton.TabIndex = 5;
			Nam_radioButton.TabStop = true;
			Nam_radioButton.Text = "Nam";
			Nam_radioButton.UseVisualStyleBackColor = true;
			// 
			// Nu_radioButton
			// 
			Nu_radioButton.AutoSize = true;
			Nu_radioButton.Location = new Point(297, 55);
			Nu_radioButton.Name = "Nu_radioButton";
			Nu_radioButton.Size = new Size(50, 24);
			Nu_radioButton.TabIndex = 6;
			Nu_radioButton.Text = "Nữ";
			Nu_radioButton.UseVisualStyleBackColor = true;
			// 
			// comboBox1
			// 
			comboBox1.FormattingEnabled = true;
			comboBox1.Location = new Point(184, 100);
			comboBox1.Name = "comboBox1";
			comboBox1.Size = new Size(151, 28);
			comboBox1.TabIndex = 7;
			// 
			// Search_button
			// 
			Search_button.Location = new Point(541, 73);
			Search_button.Name = "Search_button";
			Search_button.Size = new Size(94, 29);
			Search_button.TabIndex = 10;
			Search_button.Text = "Tìm kiếm";
			Search_button.UseVisualStyleBackColor = true;
			Search_button.Click += Search_button_Click;
			// 
			// Ten_label
			// 
			Ten_label.AutoSize = true;
			Ten_label.Location = new Point(541, 18);
			Ten_label.Name = "Ten_label";
			Ten_label.Size = new Size(32, 20);
			Ten_label.TabIndex = 11;
			Ten_label.Text = "Tên";
			// 
			// Them_button
			// 
			Them_button.Location = new Point(381, 143);
			Them_button.Name = "Them_button";
			Them_button.Size = new Size(94, 29);
			Them_button.TabIndex = 11;
			Them_button.Text = "Thêm";
			Them_button.UseVisualStyleBackColor = true;
			Them_button.Click += Them_button_Click;
			// 
			// Delete_button
			// 
			Delete_button.Location = new Point(520, 143);
			Delete_button.Name = "Delete_button";
			Delete_button.Size = new Size(94, 29);
			Delete_button.TabIndex = 12;
			Delete_button.Text = "Xóa";
			Delete_button.UseVisualStyleBackColor = true;
			// 
			// Edit_button
			// 
			Edit_button.Location = new Point(672, 143);
			Edit_button.Name = "Edit_button";
			Edit_button.Size = new Size(94, 29);
			Edit_button.TabIndex = 13;
			Edit_button.Text = "Sửa";
			Edit_button.UseVisualStyleBackColor = true;
			Edit_button.Click += Edit_button_Click;
			// 
			// KH_dataGridView
			// 
			KH_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			KH_dataGridView.Location = new Point(12, 208);
			KH_dataGridView.Name = "KH_dataGridView";
			KH_dataGridView.RowHeadersWidth = 51;
			KH_dataGridView.Size = new Size(776, 265);
			KH_dataGridView.TabIndex = 14;
			KH_dataGridView.CellMouseClick += KH_dataGridView_CellMouseClick;
			// 
			// FormQLKhachSan
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.ButtonShadow;
			ClientSize = new Size(800, 503);
			Controls.Add(KH_dataGridView);
			Controls.Add(Edit_button);
			Controls.Add(Delete_button);
			Controls.Add(Them_button);
			Controls.Add(Ten_label);
			Controls.Add(Search_button);
			Controls.Add(comboBox1);
			Controls.Add(Nu_radioButton);
			Controls.Add(Nam_radioButton);
			Controls.Add(Ten_search_textBox);
			Controls.Add(NumberRoom_textBox);
			Controls.Add(TenKhachHang_textBox);
			Controls.Add(NumberRoom_label);
			Controls.Add(LoaiPhong_label);
			Controls.Add(GioiTinh_label);
			Controls.Add(TenKhachHang_label);
			Name = "FormQLKhachSan";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Quản lý khách hàng trong khách sạn (Phạm Đức Phú - 2251172452)";
			((System.ComponentModel.ISupportInitialize)KH_dataGridView).EndInit();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label TenKhachHang_label;
		private Label GioiTinh_label;
		private Label LoaiPhong_label;
		private Label NumberRoom_label;
		private TextBox TenKhachHang_textBox;
		private TextBox NumberRoom_textBox;
		private TextBox Ten_search_textBox;
		private RadioButton Nam_radioButton;
		private RadioButton Nu_radioButton;
		private ComboBox comboBox1;
		private Button Search_button;
		private Label Ten_label;
		private Button Them_button;
		private Button Delete_button;
		private Button Edit_button;
		private DataGridView KH_dataGridView;
	}
}
