using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DAO
{
    public class DataProvider
    {
        private static DataProvider instance;

        public static DataProvider Instance 
        {
            get { if (instance == null) instance = new DataProvider(); return DataProvider.instance; } 
            private set => DataProvider.instance = value; 
        }
        public string cntstring = "Data Source=DESKTOP-SU3VIUR\\SQLEXPRESS;Initial Catalog=QLkaraoke;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public DataTable Excute(string query)
        {
            DataTable data = new DataTable();
            // dung using de tu duoc giai phong sau khi ket thuc cau lenh
            using (SqlConnection connection = new SqlConnection(cntstring))
            {
                connection.Open();
                SqlCommand command= new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter (command);
                adapter.Fill(data);
                connection.Close();
            }
            return data;
        }

        public int ExcuteNonQuery(string query)
        {
            int data = 0;
            // dung using de tu duoc giai phong sau khi ket thuc cau lenh
            using (SqlConnection connection = new SqlConnection(cntstring))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
               
                data = command.ExecuteNonQuery();
                connection.Close();
            }
            return data;
        }

        public int ExcuteScalar(string query)
        {
            object data = 0;
            // dung using de tu duoc giai phong sau khi ket thuc cau lenh
            using (SqlConnection connection = new SqlConnection(cntstring))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);

                data = command.ExecuteScalar();
                connection.Close();
            }
            return Convert.ToInt32(data);
        }
    }
}
