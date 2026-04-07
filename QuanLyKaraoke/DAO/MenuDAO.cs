using QuanLyKaraoke.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyKaraoke.DAO
{
    public class MenuDAO
    {
        private MenuDAO() { }
        private static MenuDAO instance;

        public static MenuDAO Instance 
        {
            get { if (instance == null) instance = new MenuDAO(); return instance; } 
            private set => instance = value; 
        }
        public List<Menu> LoadMenu()
        {
            List<Menu> list = new List<Menu>();
            DataTable data = DataProvider.Instance.Excute("select * from dbo.menu");
            foreach (DataRow row in data.Rows)
            {
                Menu menu = new Menu(row);
                list.Add(menu);
            }
            return list;
        }

        
    }
}
