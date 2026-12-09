namespace HotelManagement_core
{
    partial class FrmMain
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
            button1 = new Button();
            panelContent = new Panel();
            PnlSidebar = new Panel();
            btnLogout = new Button();
            panel2 = new Panel();
            btnReservs = new Button();
            btnRooms = new Button();
            btnGuests = new Button();
            btnDashboard = new Button();
            panel1 = new Panel();
            PnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(643, 564);
            button1.Name = "button1";
            button1.Size = new Size(100, 48);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.FromArgb(244, 246, 250);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 44);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(934, 580);
            panelContent.TabIndex = 1;
            panelContent.Paint += panelContent_Paint;
            // 
            // PnlSidebar
            // 
            PnlSidebar.BackColor = Color.FromArgb(32, 38, 48);
            PnlSidebar.Controls.Add(btnLogout);
            PnlSidebar.Controls.Add(panel2);
            PnlSidebar.Controls.Add(btnReservs);
            PnlSidebar.Controls.Add(btnRooms);
            PnlSidebar.Controls.Add(btnGuests);
            PnlSidebar.Controls.Add(btnDashboard);
            PnlSidebar.Dock = DockStyle.Right;
            PnlSidebar.Location = new Point(934, 0);
            PnlSidebar.Name = "PnlSidebar";
            PnlSidebar.Size = new Size(220, 624);
            PnlSidebar.TabIndex = 2;
            PnlSidebar.Paint += PnlSidebar_Paint;
            // 
            // btnLogout
            // 
            btnLogout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnLogout.BackColor = Color.FromArgb(32, 38, 48);
            btnLogout.BackgroundImage = Properties.Resources.Home1;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.ImageAlign = ContentAlignment.BottomLeft;
            btnLogout.Location = new Point(6, 388);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(208, 65);
            btnLogout.TabIndex = 2;
            btnLogout.Text = "🚪     خروج";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Location = new Point(7, 369);
            panel2.Name = "panel2";
            panel2.Size = new Size(204, 4);
            panel2.TabIndex = 1;
            // 
            // btnReservs
            // 
            btnReservs.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnReservs.BackColor = Color.FromArgb(32, 38, 48);
            btnReservs.BackgroundImage = Properties.Resources.Home1;
            btnReservs.Cursor = Cursors.Hand;
            btnReservs.FlatAppearance.BorderSize = 0;
            btnReservs.FlatStyle = FlatStyle.Flat;
            btnReservs.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReservs.ForeColor = Color.White;
            btnReservs.ImageAlign = ContentAlignment.BottomLeft;
            btnReservs.Location = new Point(6, 138);
            btnReservs.Name = "btnReservs";
            btnReservs.Size = new Size(208, 65);
            btnReservs.TabIndex = 0;
            btnReservs.Text = "📅     رزرو ها";
            btnReservs.UseVisualStyleBackColor = false;
            btnReservs.Click += MenuButton_Click;
            // 
            // btnRooms
            // 
            btnRooms.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRooms.BackColor = Color.FromArgb(32, 38, 48);
            btnRooms.BackgroundImage = Properties.Resources.Home1;
            btnRooms.Cursor = Cursors.Hand;
            btnRooms.FlatAppearance.BorderSize = 0;
            btnRooms.FlatStyle = FlatStyle.Flat;
            btnRooms.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRooms.ForeColor = Color.White;
            btnRooms.ImageAlign = ContentAlignment.BottomLeft;
            btnRooms.Location = new Point(9, 289);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(208, 65);
            btnRooms.TabIndex = 0;
            btnRooms.Text = " 🛌    اتاق ها";
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += MenuButton_Click;
            // 
            // btnGuests
            // 
            btnGuests.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnGuests.BackColor = Color.FromArgb(32, 38, 48);
            btnGuests.BackgroundImage = Properties.Resources.Home1;
            btnGuests.Cursor = Cursors.Hand;
            btnGuests.FlatAppearance.BorderSize = 0;
            btnGuests.FlatStyle = FlatStyle.Flat;
            btnGuests.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuests.ForeColor = Color.White;
            btnGuests.ImageAlign = ContentAlignment.BottomLeft;
            btnGuests.Location = new Point(6, 214);
            btnGuests.Name = "btnGuests";
            btnGuests.Size = new Size(208, 65);
            btnGuests.TabIndex = 0;
            btnGuests.Text = " 👥    مهمانان";
            btnGuests.UseVisualStyleBackColor = false;
            btnGuests.Click += MenuButton_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnDashboard.BackColor = Color.FromArgb(32, 38, 48);
            btnDashboard.BackgroundImage = Properties.Resources.Home1;
            btnDashboard.Cursor = Cursors.Hand;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.ImageAlign = ContentAlignment.BottomLeft;
            btnDashboard.Location = new Point(6, 64);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(208, 65);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "🏠     داشبورد";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += MenuButton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(41, 47, 59);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(934, 44);
            panel1.TabIndex = 3;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1154, 624);
            Controls.Add(panelContent);
            Controls.Add(panel1);
            Controls.Add(PnlSidebar);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HotelManagement";
            WindowState = FormWindowState.Maximized;
            FormClosing += FrmDashboard_FormClosing;
            PnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Panel panelContent;
        private Panel PnlSidebar;
        private Panel panel1;
        private Button btnDashboard;
        private Button btnGuests;
        private Button btnReservs;
        private Button btnRooms;
        private Panel panel2;
        private Button btnLogout;
    }
}