using QuanLyKaraoke.DAO;
using System.Windows.Forms;

namespace QuanLyKaraoke
{
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
            txtUserName.ForeColor = Color.LightGray;
            txtUserName.Text = "Username";
            this.txtUserName.Leave += new System.EventHandler(this.txtUserName_Leave);
            this.txtUserName.Enter += new System.EventHandler(this.txtUserName_Enter);

            txtPass.ForeColor = Color.LightGray;
            txtPass.Text = "Password";
            this.txtPass.Leave += new System.EventHandler(this.txtPass_Leave);
            this.txtPass.Enter += new System.EventHandler(this.txtPass_Enter);
        }


        private void txtUserName_Leave(object sender, EventArgs e)
        {
            if (txtUserName.Text == "")
            {
                txtUserName.Text = "Username";
                txtUserName.ForeColor = Color.Gray;
            }
        }

        private void txtUserName_Enter(object sender, EventArgs e)
        {
            if (txtUserName.Text == "Username")
            {
                txtUserName.Text = "";
                txtUserName.ForeColor = Color.Black;
            }
        }

        private void txtPass_Enter(object sender, EventArgs e)
        {
            if (txtPass.Text == "Password")
            {
                txtPass.Text = "";
                txtPass.ForeColor = Color.Black;
            }
        }

        private void txtPass_Leave(object sender, EventArgs e)
        {
            if (txtPass.Text == "")
            {
                txtPass.Text = "Password";
                txtPass.ForeColor = Color.Gray;
            }
        }

        private void fLogin_Load(object sender, EventArgs e)
        {
           
        }
      
        private void btnLogin_Click(object sender, EventArgs e)
        {
            
            if (LoginDAO.Instance.login(txtUserName.Text, txtPass.Text) == true)
            {
                this.Hide();
                fChucNang f = new fChucNang(txtUserName.Text);
                f.ShowDialog();       
               
              
            }
            else MessageBox.Show("Đã nhập sai, hãy nhập lại","Thông báo",MessageBoxButtons.OKCancel,MessageBoxIcon.Hand);

        }
        
        
    }
}
