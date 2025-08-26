using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MovieBookingApp
{
    public partial class HomeControl : UserControl
    {
        private string[] movieImages;
        private int currentIndex = 0;

        public HomeControl()
        {

            InitializeComponent();
            this.Dock = DockStyle.Fill;
            // Gắn sự kiện Load
            this.Load += HomeControl_Load;


        }

        private void HomeControl_Load(object sender, EventArgs e)
        {

            // Danh sách ảnh phim (link local hoặc online)
            movieImages = new string []{
        @"D:\y4\project\MovieBookingApp\image\phim1.png",
        @"D:\y4\project\MovieBookingApp\image\phim2.png",
        @"D:\y4\project\MovieBookingApp\image\phim3.png",
        @"D:\y4\project\MovieBookingApp\image\phim4.png"

       
    };


            PictureBox pic = new PictureBox();
            pic.Size = flowMovies.ClientSize; // bằng kích thước FlowLayoutPanel
            pic.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            pic.Image = Image.FromFile(movieImages[currentIndex]);
            pic.Name = "poster";

            flowMovies.Controls.Add(pic);


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(0, 0, panel1.Width, panel1.Height);
            panel1.Region = new Region(path);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chatbotform chatbot = new chatbotform();

            // Hiển thị dưới dạng cửa sổ riêng
            chatbot.Show();

        }

        private void flowMovies_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
