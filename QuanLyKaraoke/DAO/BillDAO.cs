using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DAO
{
    public class BillDAO
    {
        public BillDAO() { }
        private static BillDAO instance;

        public static BillDAO Instance
        {
            get { if (instance == null) instance = new BillDAO(); return instance; }
            private set => instance = value;
        }

        public DataTable Hienthihoadon(int id, int k)
        {
            string truyvan = $"SELECT * FROM hoadon INNER JOIN chitiethoadon ON hoadon.mahoadon = chitiethoadon.mahoadon INNER JOIN menu ON chitiethoadon.tenmonan = menu.tenmonan where hoadon.mahoadon= {id} and checked = {k}";
            DataTable data = DataProvider.Instance.Excute(truyvan);
            return data;
        }

        public int Somontrongmenu(int phong)
        {
            string query = $"SELECT COUNT(*) FROM dbo.chitiethoadon INNER JOIN dbo.hoadon ON chitiethoadon.mahoadon = hoadon.mahoadon WHERE hoadon.mahoadon = {phong} ";
            int data = DataProvider.Instance.ExcuteScalar(query);
            return data;
        }

        public int IdBill(int phong)
        {
            string query = $" select mahoadon from hoadon inner join phong on hoadon.maphong = phong.maphong where phong.maphong={phong} and checked=0";
            int data = DataProvider.Instance.ExcuteScalar(query);
            return data;
        }
        public bool Checkhoadon (int id)
        {
            string t = $"select * from dbo.hoadon where mahoadon = {id}";
            DataTable data = DataProvider.Instance.Excute(t);
            return (data.Rows.Count > 0);
        }

        public DataTable BillInformation()
        {
            string truyvan = $"SELECT * FROM dbo.hoadon ";
            DataTable data = DataProvider.Instance.Excute(truyvan);
            return data;
        }
    }
}
