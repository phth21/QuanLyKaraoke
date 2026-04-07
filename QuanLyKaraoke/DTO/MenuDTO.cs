using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DTO
{
    public class Menu

    {
        public string tenmonan {  get; set; }
        public double dongia {  get; set; }
        public string donvitinh { get; set; }
        public string loai {  get; set; }
        public Menu(string Tenmonan, double Dongia, string Donvitinh, string Loai)
        {
            tenmonan=Tenmonan;
            dongia=Dongia;
            donvitinh=Donvitinh;
            loai=Loai;
        }
        public Menu(DataRow row)
        {
            tenmonan = row["tenmonan"].ToString();
            dongia = Convert.ToDouble(row["dongia"]);
            donvitinh = row["donvitinh"].ToString();
            loai = row["loai"].ToString();
        }
    }
}
