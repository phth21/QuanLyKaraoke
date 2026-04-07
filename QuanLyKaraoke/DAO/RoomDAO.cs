using QuanLyKaraoke.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DAO
{
    public class RoomDAO
    {
        private RoomDAO() { }
        private static RoomDAO instance;

        public static RoomDAO Instance 
        { 
            get { if (instance==null) instance = new RoomDAO(); return instance; } 
            private set => instance = value;
        }
        public List<Room> LoadRoomList(int query)
        {
            List<Room> roomlist=new List<Room>();
            string s = "";
            if (query > 1)
            {
                s = "select * from dbo.phong";
            }
            else s = $"select * from dbo.phong where trangthai='{query}'";
            DataTable data = DataProvider.Instance.Excute(s);
            foreach (DataRow row in data.Rows)
            {
                Room room = new Room(row);
                roomlist.Add(room);
                 
            }
            return roomlist;
        }

        public bool ChinhSuaPhong(int phong, int k)
        {
            string query = $"update dbo.phong set trangthai={k} where maphong={phong}";
            int data = DataProvider.Instance.ExcuteNonQuery(query);
            return data > 0;
        }

        public int DemDoAnSanCo(int phong)
        {
            string query = $"SELECT COUNT(*) FROM dbo.chitiethoadon INNER JOIN dbo.hoadon ON chitiethoadon.mahoadon = hoadon.mahoadon WHERE hoadon.maphong = {phong} ";
            int data = DataProvider.Instance.ExcuteNonQuery(query);
            return data;
        }
        
    }
}
