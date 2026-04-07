using Microsoft.Data.SqlClient;
using QuanLyKaraoke.DAO;
using QuanLyKaraoke.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace QuanLyKaraoke
{
    public partial class fChucNang : Form
    {
        string user;

        public static int mahd = 100;
        int GiaHatTheoGio = 30;
        public fChucNang()
        {
            InitializeComponent();


        }
        public fChucNang(string text)
        {
            InitializeComponent();
            LoadAccount(text);
            user = text;

            LoadRoom(2);
            LoadMenu();
            LayThongTin(user);



        }

        public class CustomControl : Control
        {
            public Button _button;
            public Label _label;
            public CustomControl(Button button, Label label)
            {
                _button = button;
                _label = label;
                Height = button.Height + label.Height;
                Width = Math.Max(button.Width, label.Width);

                Controls.Add(_button);
                _button.Location = new Point(0, 0);
                Controls.Add(_label);

                _label.Location = new Point(0, button.Height);
            }
        }



        #region Tab Tài khoản

        /// <summary>
        /// Hiển thị danh sách nhân viên của quản lý
        /// </summary>
        /// <param name="k"></param>
        void LoadAccount(string k)
        {
            if (LoginDAO.Instance.CheckChucVu(k))
            {
                button2.Visible = true;

            }
            else
            {
                button2.Visible = false;
            }
        }


        /// <summary>
        /// Hiển thị thông tin nhân viên
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button9_Click(object sender, EventArgs e)
        {


            panelThongtin.Visible = true;
            panelThongtin.Location = new Point(202, 75);
            panelMK.Visible = false;
            panelBill.Visible = false;
            panelDS.Visible = false;


        }


        /// <summary>
        /// lịch sử hóa đơn
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button10_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            panelBill.Visible = true;
            panelBill.Location = new Point(202, 75);
            panelMK.Visible = false;
            panelThongtin.Visible = false;
            panelDS.Visible = false;

            int d = 0;
            DataTable data = BillDAO.Instance.BillInformation();
            foreach (DataRow row in data.Rows)
            {
                d++;

                ListViewItem nitem = new ListViewItem(d.ToString());
                nitem.SubItems.Add(row["mahoadon"].ToString());
                nitem.SubItems.Add(row["ngaythuchien"].ToString());

                nitem.SubItems.Add(row["khachhang"].ToString());

                listView1.Items.Add(nitem);

            }



        }
        /// <summary>
        /// hiển thị bill khi ấn vào chi tiết hóa đơn
        /// </summary>
        /// <param name="id"></param>
        void ShowBill(int id)
        {
            listView2.Items.Clear();
            int dem = 0;
            int tongtien = 0;

            // DataTable data = BillDAO.Instance.Hienthihoadon(id, 1);
            string truyvan = $"SELECT * FROM hoadon INNER JOIN chitiethoadon ON hoadon.mahoadon = chitiethoadon.mahoadon INNER JOIN menu ON chitiethoadon.tenmonan = menu.tenmonan where hoadon.mahoadon= {id} ";
            DataTable data = DataProvider.Instance.Excute(truyvan);
            if (data.Rows.Count > 0)
            {
                MessageBox.Show("show bill show ma hoa don" + id.ToString());
                DataRow dataRow = data.Rows[0];
                textBox5.Text = dataRow["mahoadon"].ToString();
                textBox2.Text = dataRow["khachhang"].ToString();
                textBox7.Text = dataRow["tongsotien"].ToString();
                comboBox2.Text = dataRow["phuongthucthanhtoan"].ToString();
                textBox4.Text = dataRow["maphong"].ToString();
                textBox3.Text = dataRow["giocheckin"].ToString();
                textBox9.Text = dataRow["giocheckout"].ToString();
                textBox8.Text = dataRow["tienkhachtra"].ToString();
                textBox6.Text = (Convert.ToInt32(textBox8.Text) - Convert.ToInt32(textBox7.Text)).ToString();
                MessageBox.Show("tien khach tra " + textBox8.Text);

                foreach (DataRow row in data.Rows)
                {
                    dem++;

                    ListViewItem nitem = new ListViewItem(dem.ToString());
                    nitem.SubItems.Add(row["tenmonan"].ToString());
                    nitem.SubItems.Add(row["dongia"].ToString());

                    nitem.SubItems.Add(row["soluong"].ToString());
                    int thanhtien = Convert.ToInt32(row["dongia"]) * Convert.ToInt32(row["soluong"]);
                    tongtien += thanhtien;
                    nitem.SubItems.Add(thanhtien.ToString());
                    listView2.Items.Add(nitem);

                }

                
            }
            else MessageBox.Show("khong co bang nao " + id.ToString());
            MessageBox.Show("co chay show bill");
        }

        /// <summary>
        /// tinh gio hat
        /// </summary>
        /// <param name="tongtien"></param>
        void TinhGio(int tongtien)
        {
            //ListViewItem n = new ListViewItem();
            //listView2.Items.Add(n);
            TimeSpan ts1 = TimeSpan.Parse(textBox9.Text);
            TimeSpan ts2 = TimeSpan.Parse(textBox3.Text);
            TimeSpan difference = ts1 - ts2;

            ListViewItem ni = new ListViewItem("");
            ni.SubItems.Add("Hát theo giờ");
            ni.SubItems.Add(GiaHatTheoGio.ToString());

            ni.SubItems.Add(difference.TotalHours.ToString());
            ni.SubItems.Add((difference.TotalHours * GiaHatTheoGio).ToString());
            listView2.Items.Add(ni);
            tongtien += Convert.ToInt32(difference.TotalHours * GiaHatTheoGio);
            textBox7.Text = tongtien.ToString();
        }

        /// <summary>
        /// hiển thị danh sách nhân viên
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            panelDS.Visible = true;
            panelDS.Location = new Point(202, 75);
            panelThongtin.Visible = false;
            panelBill.Visible = false;
            panelMK.Visible = false;
            listView3.Items.Clear();

            int d = 0;
            DataTable data = DataProvider.Instance.Excute("select * from dbo.account");
            foreach (DataRow row in data.Rows)
            {
                d++;
                ListViewItem newItem = new ListViewItem(d.ToString());

                newItem.SubItems.Add(row["manv"].ToString());
                newItem.SubItems.Add(row["hoten"].ToString());
                newItem.SubItems.Add(row["chucvu"].ToString());
                newItem.SubItems.Add(row["gioitinh"].ToString());
                newItem.SubItems.Add(row["sdt"].ToString());
                newItem.SubItems.Add(row["diachi"].ToString());
                listView3.Items.Add(newItem);

            }


        }
        /// <summary>
        /// nút Cập nhật mật khẩu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button11_Click(object sender, EventArgs e)
        {


            panelMK.Visible = true;
            panelMK.Location = new Point(202, 75);
            panelThongtin.Visible = false;
            panelBill.Visible = false;
            panelDS.Visible = false;
            DataRow row = LoginDAO.Instance.ThongTin(user);


        }

        string OldPass = "";
        string Acc = "";
        /// <summary>
        /// check mk cu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtMKCu_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txtMKCu.Text != OldPass)
                {
                    errorProvider1.SetError(txtMKCu, "Đã nhập sai mật khẩu");
                    txtMKMoi.ReadOnly = true;
                    txtXacNhan.ReadOnly = true;
                }
                else
                {
                    errorProvider1.Clear();
                    txtMKMoi.ReadOnly = false;
                    txtXacNhan.ReadOnly = false;
                    txtMKMoi.Focus();

                }
            }
        }
        /// <summary>
        /// check mk moi 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void txtMKMoi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {

                txtXacNhan.Focus();

            }

        }
        /// <summary>
        /// xác nhận mật khẩu mới
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void txtXacNhan_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (txtMKMoi.Text != txtXacNhan.Text)
                {
                    errorProvider2.SetError(txtXacNhan, "Đã nhập sai mật khẩu");

                }
                else errorProvider2.Clear();


            }

        }



        /// <summary>
        /// Cập nhật mật khẩu
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            if (txtMKMoi.Text != txtXacNhan.Text)
            {
                errorProvider2.SetError(txtXacNhan, "Đã nhập sai mật khẩu");
                MessageBox.Show("Hãy xác nhận lại mật khẩu mới", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            }
            else
            if (LoginDAO.Instance.DoiPass(Acc, txtMKMoi.Text))
            {
                MessageBox.Show("Cập nhật mật khẩu thành công", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
            else MessageBox.Show("nooooo");
        }

        /// <summary>
        /// Lấy thông tin nhân viên
        /// </summary>
        /// <param name="user"></param>
        void LayThongTin(string user)
        {
            DataRow row = LoginDAO.Instance.ThongTin(user);
            txtHoten.Text = (row["hoten"]).ToString();
            txtGioiTinh.Text = (row["gioitinh"]).ToString();
            txtChucVu.Text = (row["chucvu"]).ToString();
            txtDiaChi.Text = (row["diachi"]).ToString();
            txtMNV.Text = (row["manv"]).ToString();
            txtSDT.Text = (row["sdt"]).ToString();
            OldPass = row["pass"].ToString();
            Acc = row["username"].ToString();



        }
        /// <summary>
        /// Hiển thị hóa đơn chi tiết
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView1.SelectedItems[0];

                if (selectedItem.SubItems.Count >= 2)
                {
                    string idText = selectedItem.SubItems[1].Text;
                    int id = Convert.ToInt32(idText);
                    ShowBill(id);
                    int current = tabChung.SelectedIndex;
                    tabChung.SelectedIndex = current - 1;
                }
            }
            else MessageBox.Show("noo");


        }
        #endregion


        #region Tab Phòng


        /// <summary>
        /// Hiển thị phòng
        /// </summary>
        /// <param name="x"></param>

        void LoadRoom(int x)
        {
            flowLayoutPanel1.Controls.Clear();
            List<Room> list = RoomDAO.Instance.LoadRoomList(x);
            foreach (var item in list)
            {
                Button btt = new Button()
                {
                    Width = 150,
                    Height = 150

                };
                btt.Click += Btt_Click;
                btt.Tag = item;


                if (item.trangthai == 0)
                    btt.BackgroundImage = QuanLyKaraoke.Properties.Resources.anh1;
                else btt.BackgroundImage = QuanLyKaraoke.Properties.Resources.anh2;
                btt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
                Label lb = new Label();
                lb.Width = 150;
                lb.Text = item.tenphong;
                lb.TextAlign = System.Drawing.ContentAlignment.TopCenter;
                CustomControl c = new CustomControl(btt, lb);
                flowLayoutPanel1.Controls.Add(c);





            }

        }
        /// <summary>
        /// mã phòng khi ấn vào từng nút
        /// </summary>
        int phong = 0;
        /// <summary>
        /// khi ấn vào các phòng riêng
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Btt_Click(object? sender, EventArgs e)
        {
            //   sophong = (((Button)sender).Tag as Room).tenphong;
            phong = (((Button)sender).Tag as Room).maphong;
            int ktr = (((Button)sender).Tag as Room).trangthai;
            int current = tabChung.SelectedIndex;
            tabChung.SelectedIndex = current + 1;
            LoadMenu();
            // listView2.Items.Clear();
            textBox4.Text = phong.ToString();
            // neu phong day co nguoi va hoa don phong day chua xuat (checked = 0)

            if (ktr != 0)
            {

                MessageBox.Show("Btt_cltrang thai " + ktr.ToString());
                if (textBox3.Text == "") textBox3.Text = "00:00:00";
                if (textBox9.Text == "") textBox9.Text = "00:00:00";
                textBox5.Text = BillDAO.Instance.IdBill(phong).ToString();
                MessageBox.Show("day em " + textBox5.Text);
                label15.Text = (BillDAO.Instance.Somontrongmenu(Convert.ToInt32(textBox5.Text))).ToString();
                count = int.Parse(label15.Text);
                ShowBill(Convert.ToInt32(textBox5.Text));
                textBox6.Text = "0";
            }
            else
            {
                count = 0;
                textBox2.Text = "";
                label15.Text = "0";
                listView2.Items.Clear();
                textBox5.Text = (mahd).ToString();
                textBox7.Text = "0";
                textBox8.Text = "0";
                textBox6.Text = "0";
                textBox3.Text = "00:00:00";
                textBox9.Text = "00:00:00";


            }

        }


        /// <summary>
        /// khi ấn vào combobox
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem.ToString() == "Tất cả") LoadRoom(2);
            else
            if (comboBox1.SelectedItem.ToString() == "Đang sử dụng") LoadRoom(1);
            else LoadRoom(0);
        }
        #endregion


        #region Tab Menu


        /// <summary>
        /// Hiển thị menu
        /// </summary>

        void LoadMenu()
        {
            flowLayoutPanel2.Controls.Clear();
            List<Menu> list = MenuDAO.Instance.LoadMenu();
            foreach (var item in list)
            {
                if (item.tenmonan!="Hát theo giờ")
                {
                    CustomControl d = CreateMenuButton(item);
                    flowLayoutPanel2.Controls.Add(d);
                }
               

            }

        }


        /// <summary>
        /// Tạo các button trong menu
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        CustomControl CreateMenuButton(Menu item)
        {
            Button bt = new Button()
            {
                Width = 150,
                Height = 150

            };

            bt.Click += Bt_Click;
            bt.Tag = item;

            if (item.tenmonan == "Bún cá") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.bún_cá;
            if (item.tenmonan == "Vịt quay") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.vịt_quay;
            if (item.tenmonan == "Trứng vịt lộn") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.trứng_vịt_lộn;
            if (item.tenmonan == "Trà sữa chân trâu đường đen") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.trà_sữa;
            if (item.tenmonan == "Sườn xào chua ngọt") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.sườn_xào;
            if (item.tenmonan == "Trà olong") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.trà_ô_long;
            if (item.tenmonan == "Bún thịt nướng") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.bún_thịt_nướng;
            if (item.tenmonan == "Thịt chó") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.thịt_chó;
            if (item.tenmonan == "Nước mía") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.nước_mía;
            if (item.tenmonan == "Nước ép") bt.BackgroundImage = QuanLyKaraoke.Properties.Resources.nước_ép;

            bt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            Label lb = new Label();
            lb.Height = 50;
            lb.Width = 150;
            lb.Text = item.tenmonan + Environment.NewLine + item.dongia + ".000 VND/ " + item.donvitinh;
            lb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            CustomControl d = new CustomControl(bt, lb);


            return d;
        }

        bool SelectedButton = false;
        int price = 0;
        string food = "";
        /// <summary>
        /// check xem ô ấy có được chọn không
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void Bt_Click(object? sender, EventArgs e)
        {
            SelectedButton = true;
            price =Convert.ToInt32 ((((Button)sender).Tag as Menu).dongia);
            food = (((Button)sender).Tag as Menu).tenmonan;
            numericUpDown1.Value = 0;

        }


        /// <summary>
        /// Nút tìm kiếm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            Filter(textBox1.Text, "tenmonan");



        }
        /// <summary>
        /// bộ lọc để tìm kiếm (thanh tìm kiếm / bộ lọc món ăn, đồ uống)
        /// </summary>
        /// <param name="query"></param>
        /// <param name="value"></param>
        void Filter(string query, string value)
        {



            flowLayoutPanel2.Controls.Clear();
            List<Menu> list = MenuDAO.Instance.LoadMenu();
            foreach (var item in list)
                if ((item.loai.Contains(query) && value == "loai") || (item.tenmonan.Contains(query) && value == "tenmonan"))
                {

                    CustomControl d = CreateMenuButton(item);
                    flowLayoutPanel2.Controls.Add(d);
                }
        }
        /// <summary>
        /// Hiện tất cả món ăn
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btAll_Click(object sender, EventArgs e)
        {
            LoadMenu();
        }

        /// <summary>
        /// Hiện đồ ăn
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void btFood_Click(object sender, EventArgs e)
        {
            Filter("Đồ ăn", "loai");
        }
        /// <summary>
        /// Hiện đồ uống
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btDrink_Click(object sender, EventArgs e)
        {
            Filter("Đồ uống", "loai");
        }
        /// <summary>
        /// Khi ấn vào giỏ hàng sẽ hiển thị hóa đơn chi tiết
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            int current = tabChung.SelectedIndex;
            tabChung.SelectedIndex = current + 1;

        }

        /// <summary>
        /// Nút thêm
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            LoadBill(food);
            label15.Text = count.ToString();

        }

        #endregion


        #region Tab Hóa đơn
        /// <summary>
        /// tiền trả lại
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBox8_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                textBox6.Text = (Convert.ToInt32(textBox8.Text) - Convert.ToInt32(textBox7.Text)).ToString();
            }
        }
        private void textBox9_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                TinhGio(total);
                textBox7.Text = total.ToString();
            }
        }



        int count = 0;
        int total = 0;
        /// <summary>
        /// hiển thị bill khi thêm đồ ăn vào
        /// </summary>
        /// <param name="name"></param>
        void LoadBill(string name)
        {
            //if (name != " ")
            {
                //listView2.Items.Clear();
                total = Convert.ToInt32(textBox7.Text);
                int quantity = Convert.ToInt32(numericUpDown1.Value);
                int check = IsFoodInMenu(listView2, name);
                //if (textBox3.Text != "00:00:00" && textBox9.Text != "00:00:00") TinhGio(total); 
                // neu mon an chua co trong item
                if (check == -1)
                {
                    count++;

                    ListViewItem newItem = new ListViewItem(count.ToString());
                    newItem.SubItems.Add(name);
                    newItem.SubItems.Add(price.ToString());
                    newItem.SubItems.Add(quantity.ToString());
                    newItem.SubItems.Add((price * Convert.ToInt32(quantity)).ToString());
                    total += (price * Convert.ToInt32(quantity));
                    listView2.Items.Add(newItem);

                }
                else
                {

                    ListViewItem item = listView2.Items[check];
                    int currentQuantity = Convert.ToInt32(item.SubItems[3].Text);
                    item.SubItems[3].Text = (currentQuantity + quantity).ToString();
                    item.SubItems[4].Text = ((currentQuantity + quantity) * Convert.ToInt32(item.SubItems[2].Text)).ToString();
                    total += (int)(quantity * Convert.ToInt32(item.SubItems[2].Text));
                }
                textBox7.Text = total.ToString();

            }
        }
        /// <summary>
        /// Check xem món đấy có trong menu chưa
        /// </summary>
        /// <param name="listView"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        int IsFoodInMenu(ListView listView, string name)
        {

            for (int i = 0; i < listView.Items.Count; i++)
            {
                ListViewItem item = listView.Items[i];
                if (item.SubItems[1].Text == name) return i;
            }
            return -1;
        }







        /// <summary>
        /// cập nhật db sau mỗi lần lưu hóa đơn, xuất hóa đo
        /// </summary>
        /// <returns></returns>
        bool UpdateBill(int g)
        {
            string phuongthucthanhtoan = "";
            string khachhang = "";
            string giocheckout = "00:00:00";
            int tienkhachtra = 0;
            int mahoadon = int.Parse(textBox5.Text);
            MessageBox.Show("cua em day " + textBox5.Text);

            int maphong = int.Parse(textBox4.Text);
            int tongsotien = int.Parse(textBox7.Text);
            if (comboBox2.SelectedIndex != 1) phuongthucthanhtoan = comboBox2.Text;
            khachhang = textBox2.Text;
            DateTime ngaythuchien = dateTimePicker1.Value;
            if (textBox8.Text != "") tienkhachtra = int.Parse(textBox8.Text);
            MessageBox.Show("tien khach tra " + textBox8.Text);
            string giocheckin = textBox3.Text;
            if (textBox9.Text != "") giocheckout = textBox9.Text;


            DateTime gioCheckinDateTime;
            DateTime gioCheckoutDateTime;

            if (DateTime.TryParseExact(giocheckin, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out gioCheckinDateTime) &&
                DateTime.TryParseExact(giocheckout, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out gioCheckoutDateTime))
            {
                string gioCheckinFormatted = gioCheckinDateTime.ToString("HH:mm:ss");
                string gioCheckoutFormatted = gioCheckoutDateTime.ToString("HH:mm:ss");

            }
            


            string query1, query2;
            int j;
            // đã tồn tại trong hóa đơn
            if (BillDAO.Instance.Checkhoadon(mahoadon))
            {
                MessageBox.Show("loi tai update");
                query1 = $"update dbo.hoadon set maphong = {maphong}, phuongthucthanhtoan = N'{phuongthucthanhtoan}', tongsotien = {tongsotien}, khachhang = N'{khachhang}', ngaythuchien = '{ngaythuchien.ToString("yyyy-MM-dd")}', giocheckin = '{giocheckin}', giocheckout = '{giocheckout}', tienkhachtra = '{tienkhachtra}', checked = {g} where mahoadon = {mahoadon}";
                j = 1;
            }
            else
            {
                MessageBox.Show("loi tai insert");
                query1 = $"insert into dbo.hoadon (mahoadon, maphong, phuongthucthanhtoan, tongsotien, khachhang, ngaythuchien, giocheckin, giocheckout, tienkhachtra, checked) values ({mahoadon}, {maphong}, N'{phuongthucthanhtoan}', {tongsotien}, N'{khachhang}', '{ngaythuchien.ToString("yyyy-MM-dd")}', '{giocheckin}', '{giocheckout}', '{tienkhachtra}', 0)";
                j = 0;
            }
            int data1 = DataProvider.Instance.ExcuteNonQuery(query1);

            MessageBox.Show("dung goi");
            foreach (ListViewItem item in listView2.Items)
            {
                string ten = item.SubItems[1].Text; // Value of column 1
                string sluong = item.SubItems[3].Text; // Value of column 2
                //nếu món đấy chưa có trong hóa đơn               
                string r = $"select * from dbo.chitiethoadon where tenmonan=N'{ten}' and mahoadon={mahoadon}";
                DataTable dataTable = DataProvider.Instance.Excute(r);
                if (dataTable.Rows.Count == 0) 
                {
                     query2 = $"INSERT INTO chitiethoadon (mahoadon, tenmonan, soluong) VALUES ({mahoadon}, N'{ten}', {Convert.ToInt32(sluong)})";
                }
                else
                {

                    query2 = $"UPDATE dbo.chitiethoadon SET soluong = {Convert.ToInt32(sluong)} WHERE mahoadon = {mahoadon} AND tenmonan = N'{ten}'";

                }




                int data2 = DataProvider.Instance.ExcuteNonQuery(query2);
                MessageBox.Show("data 2 " + data2.ToString());

            }
            return (data1 > 0);
        }

        /// <summary>
        /// xuat hoa don
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            string f = $"update dbo.hoadon set checked = 1 where mahoadon = {BillDAO.Instance.IdBill(phong)}";
            int o = DataProvider.Instance.ExcuteNonQuery(f);

            if (RoomDAO.Instance.ChinhSuaPhong(phong, 0) && UpdateBill(1))
            {
                MessageBox.Show("Xuất hóa đơn thành công", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LoadRoom(2);
            }
            else MessageBox.Show("khummmmm");
        }


        /// <summary>
        /// luu hoa don
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btLuu_Click(object sender, EventArgs e)
        {

            bool c1 = (RoomDAO.Instance.ChinhSuaPhong(phong, 1));
            LoadRoom(2);
            if (UpdateBill(0)) MessageBox.Show("Lưu hóa đơn thành công", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            else MessageBox.Show("khummmmm");

        }
        /// <summary>
        /// bấm tính giờ thì nó mới hiện giờ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btt_TinhGio_Click(object sender, EventArgs e)
        {
            TinhGio(Convert.ToInt32(textBox7.Text));
            textBox6.Text = (Convert.ToInt32(textBox8.Text) - Convert.ToInt32(textBox7.Text)).ToString();
        }

        #endregion















        



    }

}
