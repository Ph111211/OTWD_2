using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace OTWD_2
{
	public class QLKHService
	{
		public DataTable GetData()
		{
			DataTable dt = new DataTable();
			using (var cn = DataConnection.GetConnection())
			{
				cn.Open();
				var cmd = cn.CreateCommand();
				cmd.CommandText = "SELECT * FROM KhachHang";
				var da = new SqlDataAdapter(cmd);
				da.Fill(dt);
			}
			return dt;
		}

		public void editData(DataRow dr)
		{
			using (var cn = DataConnection.GetConnection())
			{
				cn.Open();
				var cmd = cn.CreateCommand();
				cmd.CommandText = "UPDATE KhachHang SET HoTen = @HoTen, GioiTinh = @GioiTinh, LoaiPhong = @LoaiPhong, SoPhongThue = @SoPhongThue WHERE MaKH = @MaKH";
				cmd.Parameters.AddWithValue("@MaKH", dr["MaKH"]);
				cmd.Parameters.AddWithValue("@HoTen", dr["HoTen"]);
				cmd.Parameters.AddWithValue("@GioiTinh", dr["GioiTinh"]);
				cmd.Parameters.AddWithValue("@LoaiPhong", dr["LoaiPhong"]);
				cmd.Parameters.AddWithValue("@SoPhongThue", dr["SoPhongThue"]);
				cmd.ExecuteNonQuery();
			}
		}

		public DataTable SearchData(string Hoten)
		{
			using (var cn = DataConnection.GetConnection())
			{
				cn.Open();
				var cmd = cn.CreateCommand();
				cmd.CommandText = "SELECT * FROM KhachHang WHERE HoTen LIKE @query";
				cmd.Parameters.AddWithValue("@query", Hoten);
				var da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);
				return dt;
			}
		}

		public void AddData(int MaKH,string Hoten, string GioiTinh, string LoaiPhong, string SoPhong)
		{
			using (var cnn = DataConnection.GetConnection())
			{
				cnn.Open();
				var cmd = cnn.CreateCommand();
				cmd.CommandText = "INSERT INTO KhachHang (MaKH,HoTen, GioiTinh, LoaiPhong, SoPhongThue) VALUES (@MaKH,@HoTen, @GioiTinh, @LoaiPhong, @SoPhongThue)";
				cmd.Parameters.AddWithValue("@MaKH", MaKH);
				cmd.Parameters.AddWithValue("@HoTen", Hoten);
				cmd.Parameters.AddWithValue("@GioiTinh", GioiTinh);
				cmd.Parameters.AddWithValue("@LoaiPhong", LoaiPhong);
				cmd.Parameters.AddWithValue("@SoPhongThue", SoPhong);
				cmd.ExecuteNonQuery();
			}
		}
	}
}