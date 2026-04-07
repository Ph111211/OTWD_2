using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace OTWD_2
{
	internal class DataConnection
	{
		private static string cnStr = @"Server=localhost;Database=QLKhachHang1;Trusted_Connection=True;";

		public static SqlConnection GetConnection()
		{
			return new SqlConnection(cnStr);
		}
	}
}