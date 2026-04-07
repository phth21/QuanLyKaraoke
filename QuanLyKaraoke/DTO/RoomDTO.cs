using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DTO
{
    public class Room
    {
        public int maphong { get; set; }
        public string tenphong { get; set; }
        public int trangthai { get; set; }
        public Room(int Maphong, string Tenphong, int Trangthai) 
        { 
            maphong = Maphong;
            tenphong = Tenphong;
            trangthai = Trangthai;
        }
        public Room(DataRow row)
        {
            maphong = Convert.ToInt32(row["maphong"]);
            tenphong = Convert.ToString(row["tenphong"]);
            trangthai = Convert.ToInt32(row["trangthai"]);
           
        }
    }
}
