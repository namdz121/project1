using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MovieBookingApp
{
    public partial class chatbotform : Form
    {
        public chatbotform()
        {
            InitializeComponent();

        }
        private string AskChatbot(string question)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = @"C:\Users\NAM\AppData\Local\Programs\Python\Python313\python.exe"; // đường dẫn Python
            psi.Arguments = $"D:/y4/project/MovieBookingApp/AI/movie_chatbot.py \"{question}\""; // truyền câu hỏi
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            using (Process process = Process.Start(psi))
            {
                using (StreamReader reader = process.StandardOutput)
                {
                    string result = reader.ReadToEnd();
                    return result.Trim();
                }
            }
        }
        private string GetChatbotAnswer(string question)
        {
            if (question.ToLower().Contains("hành động"))
                return "Một số phim hành động hay: John Wick, Fast & Furious, The Dark Knight...";
            else if (question.ToLower().Contains("tình cảm"))
                return "Bạn có thể xem: The Notebook, La La Land, Me Before You...";
            else
                return "Xin lỗi, tôi chưa có gợi ý cho câu hỏi này.";
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string question = textBoxQuestion.Text; // Lấy nội dung người dùng nhập
            if (string.IsNullOrWhiteSpace(question))
                return;

            // Hiển thị câu hỏi
            richTextBoxChat.AppendText("Bạn: " + question + Environment.NewLine);

            // Gọi chatbot Python
            string answer = AskChatbot(question);

            // Hiển thị câu trả lời từ Python
            richTextBoxChat.AppendText("Chatbot: " + answer + Environment.NewLine + Environment.NewLine);

            // Cuộn xuống cuối cùng
            richTextBoxChat.SelectionStart = richTextBoxChat.Text.Length;
            richTextBoxChat.ScrollToCaret();

            // Xóa nội dung đã nhập
            textBoxQuestion.Clear();
        }

        private void richTextBoxChat_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxQuestion_TextChanged(object sender, EventArgs e)
        {

        }

        private void chatbotform_Load(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
