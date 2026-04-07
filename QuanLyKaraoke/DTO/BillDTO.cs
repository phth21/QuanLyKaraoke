using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DTO
{
    public class Bill
    {
        public string mahoadon {  get; set; }
        public int maphong { get; set; }
        public string phuongthucthanhtoan { get; set; }
        public decimal tongsotien {  get; set; }
        public DateTime ngaythuchien { get; set; }
        public string checkin { get; set; }
        public string checkout { get; set; }
        public Bill(DataRow row)
        {
            mahoadon = row["mahoadon"].ToString();
            maphong = Convert.ToInt32(row["maphong"]);
            phuongthucthanhtoan = row["phuongthucthanhtoan"].ToString();
            tongsotien = Convert.ToDecimal(row["tongsotien"]);
            ngaythuchien = Convert.ToDateTime(row["ngaythuchien"]).Date;
            checkin = row["checkin"].ToString();
            checkout = row["checkout"].ToString();

        }
    }
}
