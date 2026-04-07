using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DAO
{
    public class LoginDAO
    {
        public LoginDAO() { }
        private static LoginDAO instance;

        public static LoginDAO Instance
        {
            get { if (instance == null) instance = new LoginDAO(); return instance; }
            private set => instance = value;
        }
        public  bool login (string username, string password)
        {
            string query = $"select * from dbo.account where username='{username}' and pass='{password}'";
            DataTable result = DataProvider.Instance.Excute(query);
            return result.Rows.Count > 0;

        }
        public  bool CheckChucVu(string username)
        {
            string query = $"select * from dbo.account where username = '{username}' and chucvu=N'Quản lý'";
            DataTable result = DataProvider.Instance.Excute(query);
            return result.Rows.Count > 0;
            
        }
        public  DataRow ThongTin(string username)
        {
            DataTable data = DataProvider.Instance.Excute($"select * from dbo.account where username = '{username}'");
            return data.Rows[0];
                
        }

        public  bool DoiPass(string username, string password)
        {
          
            string query = $"UPDATE dbo.account SET pass = '{password}' WHERE username = '{username}'";
            int data = DataProvider.Instance.ExcuteNonQuery(query);
            return data > 0;
        }

       


            

    }
}
