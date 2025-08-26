namespace MovieBookingApp
{
    partial class movie
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btn_movie = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnHamburger = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btn_history = new System.Windows.Forms.Button();
            this.btn_food = new System.Windows.Forms.Button();
            this.btn_home = new System.Windows.Forms.Button();
            this.btn_setting = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuTimer = new System.Windows.Forms.Timer(this.components);
            this.panel2.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_movie
            // 
            this.btn_movie.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_movie.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_movie.FlatAppearance.BorderSize = 0;
            this.btn_movie.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_movie.Location = new System.Drawing.Point(3, 359);
            this.btn_movie.Name = "btn_movie";
            this.btn_movie.Size = new System.Drawing.Size(194, 172);
            this.btn_movie.TabIndex = 2;
            this.btn_movie.Text = "button3";
            this.btn_movie.UseVisualStyleBackColor = true;
            this.btn_movie.Click += new System.EventHandler(this.btn_movie_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnHamburger);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(801, 890);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // btnHamburger
            // 
            this.btnHamburger.Location = new System.Drawing.Point(203, 0);
            this.btnHamburger.Name = "btnHamburger";
            this.btnHamburger.Size = new System.Drawing.Size(159, 90);
            this.btnHamburger.TabIndex = 2;
            this.btnHamburger.Text = "button1";
            this.btnHamburger.UseVisualStyleBackColor = true;
            this.btnHamburger.Click += new System.EventHandler(this.btnHamburger_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panelMenu.ColumnCount = 1;
            this.panelMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.panelMenu.Controls.Add(this.btn_history, 0, 1);
            this.panelMenu.Controls.Add(this.btn_movie, 0, 2);
            this.panelMenu.Controls.Add(this.btn_food, 0, 3);
            this.panelMenu.Controls.Add(this.btn_home, 0, 0);
            this.panelMenu.Controls.Add(this.btn_setting, 0, 4);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.RowCount = 5;
            this.panelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.panelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.panelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.panelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.panelMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.panelMenu.Size = new System.Drawing.Size(200, 890);
            this.panelMenu.TabIndex = 0;
            this.panelMenu.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMenu_Paint);
            // 
            // btn_history
            // 
            this.btn_history.Cursor = System.Windows.Forms.Cursors.Default;
            this.btn_history.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_history.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_history.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_history.Location = new System.Drawing.Point(3, 181);
            this.btn_history.Name = "btn_history";
            this.btn_history.Size = new System.Drawing.Size(194, 172);
            this.btn_history.TabIndex = 1;
            this.btn_history.Text = "button2";
            this.btn_history.UseVisualStyleBackColor = true;
            this.btn_history.Click += new System.EventHandler(this.btn_history_Click);
            // 
            // btn_food
            // 
            this.btn_food.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_food.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_food.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_food.Location = new System.Drawing.Point(3, 537);
            this.btn_food.Name = "btn_food";
            this.btn_food.Size = new System.Drawing.Size(194, 172);
            this.btn_food.TabIndex = 3;
            this.btn_food.Text = "button4";
            this.btn_food.UseVisualStyleBackColor = true;
            this.btn_food.Click += new System.EventHandler(this.btn_food_Click);
            // 
            // btn_home
            // 
            this.btn_home.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_home.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_home.Font = new System.Drawing.Font("Microsoft Sans Serif", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_home.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.btn_home.Location = new System.Drawing.Point(3, 3);
            this.btn_home.Name = "btn_home";
            this.btn_home.Size = new System.Drawing.Size(194, 172);
            this.btn_home.TabIndex = 0;
            this.btn_home.Text = "⌂";
            this.btn_home.UseVisualStyleBackColor = true;
            this.btn_home.Click += new System.EventHandler(this.btn_home_Click);
            // 
            // btn_setting
            // 
            this.btn_setting.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btn_setting.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_setting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_setting.Location = new System.Drawing.Point(3, 715);
            this.btn_setting.Name = "btn_setting";
            this.btn_setting.Size = new System.Drawing.Size(194, 172);
            this.btn_setting.TabIndex = 4;
            this.btn_setting.Text = "👤\r\n";
            this.btn_setting.UseVisualStyleBackColor = true;
            this.btn_setting.Click += new System.EventHandler(this.btn_setting_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.panelMenu);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(801, 890);
            this.panel1.TabIndex = 0;
            // 
            // menuTimer
            // 
            this.menuTimer.Tick += new System.EventHandler(this.menuTimer_Tick);
            // 
            // movie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(801, 890);
            this.Controls.Add(this.panel1);
            this.Name = "movie";
            this.Text = "Movie app";
            this.Load += new System.EventHandler(this.movie_Load);
            this.panel2.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_movie;

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TableLayoutPanel panelMenu;
        private System.Windows.Forms.Button btn_history;
        private System.Windows.Forms.Button btn_food;
        private System.Windows.Forms.Button btn_setting;
        private System.Windows.Forms.Button btn_home;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnHamburger;
        private System.Windows.Forms.Timer menuTimer;
    }
}

