using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieBookingApp
{
    public partial class movie : Form
    {
        private bool isCollapsed;

        public movie()
        {
            InitializeComponent();
            btn_home.Click += btn_home_Click;
            btn_history.Click += btn_history_Click;
            btn_movie.Click += btn_movie_Click;
            btn_food.Click += btn_food_Click;
            btn_setting.Click += btn_setting_Click;

        }


        private void movie_Load(object sender, EventArgs e)
        {
            // Tạo instance của HomeControl
            HomeControl home = new HomeControl();
            home.Dock = DockStyle.Fill;
            btnHamburger.Parent = panel1;
            btnHamburger.Location = new Point(0, 0); // góc trái trên cùng
            btnHamburger.BringToFront();
            panelMenu.Width = 0;



            // Thêm vào panel2
            panel2.Controls.Clear();  // Xóa các control cũ (nếu có)
            panel2.Controls.Add(home); // Thêm HomeControl vào panel2
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            var trangChu = new HomeControl();  // UserControl bạn tự tạo
            trangChu.Dock = DockStyle.Fill;
            panel2.Controls.Add(trangChu);
        }

        private void btn_history_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            var lichSu = new HistoryControl();
            lichSu.Dock = DockStyle.Fill;
            panel2.Controls.Add(lichSu);
        }

        private void btn_movie_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            var moVie = new MovieControl();
            moVie.Dock = DockStyle.Fill;
            panel2.Controls.Add(moVie);
        }

        private void btn_food_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            var Food = new FoodControl();
            Food.Dock = DockStyle.Fill;
            panel2.Controls.Add(Food);
        }

        private void btn_setting_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            var setTing = new SettingControl();
            setTing.Dock = DockStyle.Fill;
            panel2.Controls.Add(setTing);
        }



        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHamburger_Click(object sender, EventArgs e)
        {
            menuTimer.Start(); // bắt đầu animation
        }

        private void menuTimer_Tick(object sender, EventArgs e)
        {
            if (isCollapsed)
            {
                panelMenu.Width += 40; // tăng dần chiều rộng
                if (panelMenu.Width >= 100) // tới full width thì dừng
                {
                    menuTimer.Stop();
                    isCollapsed = false;
                }
            }
            else
            {
                panelMenu.Width -= 40; // giảm dần chiều rộng
                if (panelMenu.Width <= 0) // về 0 thì dừng
                {
                    menuTimer.Stop();
                    isCollapsed = true;
                }
            }

            // Đảm bảo nút hamburger luôn nổi lên trên
            btnHamburger.BringToFront();
        }
    }
}
