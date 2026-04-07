using Azure.Identity;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DTO
{
    public class Account
    {
        public string username {  get; set; }
        public string pass { get; set; }
        public string hoten { get; set; }
        public string manv {  get; set; }
        public string chucvu {  get; set; }
        public string gioitinh {  get; set; }
        public string sdt {  get; set; }
        public string diachi { get; set; }
        public Account(string Username, string Pass, string Hoten, string Manv, string Chucvu, string Gioitinh, string Sdt, string Diachi)
        {
            username = Username;
            pass = Pass;
            hoten = Hoten;
            manv = Manv;
            chucvu = Chucvu;
            gioitinh = Gioitinh;
            sdt = Sdt;
            diachi = Diachi;
        }
        //public Account (DataRow row)
        //{
        //    username = row["username"].ToString();
        //    pass = row["pass"].ToString();
        //    hoten = row["hoten"].ToString();
        //    manv = row["manv"].ToString();
        //    chucvu = row["chucvu"].ToString();
        //    gioitinh= row["gioitinh"].ToString();
        //    sdt = row["sdt"].ToString();
        //    diachi = row["diachi"].ToString();

        //}
    }
}
