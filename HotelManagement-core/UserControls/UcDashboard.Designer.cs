namespace HotelManagement_core.UserControls
{
    partial class UcDashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            PanelWelcome = new Panel();
            lblSubtitle = new Label();
            lblDate = new Label();
            lblWelcome = new Label();
            panel1 = new Panel();
            pnlStats = new Panel();
            pnlCard4 = new Panel();
            lblValue4 = new Label();
            lblTitle4 = new Label();
            lblIcon4 = new Label();
            panel2 = new Panel();
            lblValue3 = new Label();
            lblTitle3 = new Label();
            lblIcon3 = new Label();
            pnlCard2 = new Panel();
            lblValue2 = new Label();
            lblIcon2 = new Label();
            lblTitle2 = new Label();
            pnlCard1 = new Panel();
            lblIcon1 = new Label();
            lblTitle1 = new Label();
            lblValue1 = new Label();
            dgvReservations = new DataGridView();
            PanelWelcome.SuspendLayout();
            pnlStats.SuspendLayout();
            pnlCard4.SuspendLayout();
            panel2.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();
            // 
            // PanelWelcome
            // 
            PanelWelcome.BackColor = Color.FromArgb(244, 246, 250);
            PanelWelcome.Controls.Add(lblSubtitle);
            PanelWelcome.Controls.Add(lblDate);
            PanelWelcome.Controls.Add(lblWelcome);
            PanelWelcome.Dock = DockStyle.Top;
            PanelWelcome.Location = new Point(0, 0);
            PanelWelcome.Name = "PanelWelcome";
            PanelWelcome.Size = new Size(712, 75);
            PanelWelcome.TabIndex = 3;
            PanelWelcome.Paint += PanelWelcome_Paint;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 13F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(389, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Padding = new Padding(0, 0, 20, 0);
            lblSubtitle.RightToLeft = RightToLeft.Yes;
            lblSubtitle.Size = new Size(266, 30);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "خلاصه وضعیت امروز هتل";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 12F);
            lblDate.ForeColor = Color.FromArgb(107, 114, 128);
            lblDate.Location = new Point(65, 23);
            lblDate.Name = "lblDate";
            lblDate.Padding = new Padding(20, 0, 0, 0);
            lblDate.RightToLeft = RightToLeft.Yes;
            lblDate.Size = new Size(40, 28);
            lblDate.TabIndex = 1;
            lblDate.Text = "-";
            lblDate.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblWelcome
            // 
            lblWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(31, 42, 68);
            lblWelcome.Location = new Point(428, 0);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Padding = new Padding(0, 0, 20, 0);
            lblWelcome.RightToLeft = RightToLeft.Yes;
            lblWelcome.Size = new Size(218, 40);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "سلام مدیر عزیز";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(214, 173, 96);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 75);
            panel1.Name = "panel1";
            panel1.Size = new Size(712, 12);
            panel1.TabIndex = 4;
            // 
            // pnlStats
            // 
            pnlStats.BackColor = Color.FromArgb(244, 246, 250);
            pnlStats.Controls.Add(pnlCard4);
            pnlStats.Controls.Add(panel2);
            pnlStats.Controls.Add(pnlCard2);
            pnlStats.Controls.Add(pnlCard1);
            pnlStats.Dock = DockStyle.Top;
            pnlStats.Location = new Point(0, 87);
            pnlStats.Name = "pnlStats";
            pnlStats.Size = new Size(712, 120);
            pnlStats.TabIndex = 5;
            // 
            // pnlCard4
            // 
            pnlCard4.BackColor = Color.White;
            pnlCard4.Controls.Add(lblValue4);
            pnlCard4.Controls.Add(lblTitle4);
            pnlCard4.Controls.Add(lblIcon4);
            pnlCard4.Dock = DockStyle.Right;
            pnlCard4.Location = new Point(1, 0);
            pnlCard4.Margin = new Padding(10);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(180, 120);
            pnlCard4.TabIndex = 6;
            // 
            // lblValue4
            // 
            lblValue4.AutoSize = true;
            lblValue4.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValue4.ForeColor = Color.FromArgb(31, 42, 68);
            lblValue4.Location = new Point(25, 85);
            lblValue4.Name = "lblValue4";
            lblValue4.Size = new Size(133, 34);
            lblValue4.TabIndex = 5;
            lblValue4.Text = "78,500,000";
            // 
            // lblTitle4
            // 
            lblTitle4.AutoSize = true;
            lblTitle4.Font = new Font("Vazirmatn ExtraLight", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle4.Location = new Point(0, 55);
            lblTitle4.Name = "lblTitle4";
            lblTitle4.Size = new Size(186, 32);
            lblTitle4.TabIndex = 5;
            lblTitle4.Text = "درآمد ماهانه (تومان)";
            // 
            // lblIcon4
            // 
            lblIcon4.AutoSize = true;
            lblIcon4.Font = new Font("Segoe UI", 25F);
            lblIcon4.ForeColor = Color.FromArgb(31, 42, 68);
            lblIcon4.Location = new Point(54, 1);
            lblIcon4.Name = "lblIcon4";
            lblIcon4.Size = new Size(74, 57);
            lblIcon4.TabIndex = 5;
            lblIcon4.Text = "💰";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(lblValue3);
            panel2.Controls.Add(lblTitle3);
            panel2.Controls.Add(lblIcon3);
            panel2.Dock = DockStyle.Right;
            panel2.Location = new Point(181, 0);
            panel2.Margin = new Padding(10);
            panel2.Name = "panel2";
            panel2.Size = new Size(171, 120);
            panel2.TabIndex = 2;
            // 
            // lblValue3
            // 
            lblValue3.AutoSize = true;
            lblValue3.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValue3.ForeColor = Color.FromArgb(31, 42, 68);
            lblValue3.Location = new Point(57, 85);
            lblValue3.Name = "lblValue3";
            lblValue3.Size = new Size(54, 34);
            lblValue3.TabIndex = 4;
            lblValue3.Text = "342";
            // 
            // lblTitle3
            // 
            lblTitle3.AutoSize = true;
            lblTitle3.Font = new Font("Vazirmatn ExtraLight", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle3.Location = new Point(34, 56);
            lblTitle3.Name = "lblTitle3";
            lblTitle3.Size = new Size(109, 32);
            lblTitle3.TabIndex = 4;
            lblTitle3.Text = "ورودی امروز";
            // 
            // lblIcon3
            // 
            lblIcon3.AutoSize = true;
            lblIcon3.Font = new Font("Segoe UI", 25F);
            lblIcon3.ForeColor = Color.FromArgb(31, 42, 68);
            lblIcon3.Location = new Point(47, 3);
            lblIcon3.Name = "lblIcon3";
            lblIcon3.Size = new Size(71, 57);
            lblIcon3.TabIndex = 4;
            lblIcon3.Text = "🚪";
            // 
            // pnlCard2
            // 
            pnlCard2.BackColor = Color.White;
            pnlCard2.Controls.Add(lblValue2);
            pnlCard2.Controls.Add(lblIcon2);
            pnlCard2.Controls.Add(lblTitle2);
            pnlCard2.Dock = DockStyle.Right;
            pnlCard2.Location = new Point(352, 0);
            pnlCard2.Margin = new Padding(10);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(180, 120);
            pnlCard2.TabIndex = 1;
            // 
            // lblValue2
            // 
            lblValue2.AutoSize = true;
            lblValue2.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValue2.ForeColor = Color.FromArgb(31, 42, 68);
            lblValue2.Location = new Point(65, 85);
            lblValue2.Name = "lblValue2";
            lblValue2.Size = new Size(61, 34);
            lblValue2.TabIndex = 3;
            lblValue2.Text = "96%";
            // 
            // lblIcon2
            // 
            lblIcon2.AutoSize = true;
            lblIcon2.Font = new Font("Segoe UI", 25F);
            lblIcon2.ForeColor = Color.FromArgb(31, 42, 68);
            lblIcon2.Location = new Point(54, 3);
            lblIcon2.Name = "lblIcon2";
            lblIcon2.Size = new Size(80, 57);
            lblIcon2.TabIndex = 3;
            lblIcon2.Text = "📊";
            // 
            // lblTitle2
            // 
            lblTitle2.AutoSize = true;
            lblTitle2.Font = new Font("Vazirmatn ExtraLight", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle2.Location = new Point(51, 56);
            lblTitle2.Name = "lblTitle2";
            lblTitle2.Size = new Size(99, 32);
            lblTitle2.TabIndex = 0;
            lblTitle2.Text = "نرخ اشغال";
            lblTitle2.Click += label1_Click;
            // 
            // pnlCard1
            // 
            pnlCard1.BackColor = Color.White;
            pnlCard1.Controls.Add(lblIcon1);
            pnlCard1.Controls.Add(lblTitle1);
            pnlCard1.Controls.Add(lblValue1);
            pnlCard1.Dock = DockStyle.Right;
            pnlCard1.Location = new Point(532, 0);
            pnlCard1.Margin = new Padding(15, 10, 10, 10);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(180, 120);
            pnlCard1.TabIndex = 0;
            // 
            // lblIcon1
            // 
            lblIcon1.AutoSize = true;
            lblIcon1.Font = new Font("Segoe UI", 25F);
            lblIcon1.ForeColor = Color.FromArgb(31, 42, 68);
            lblIcon1.Location = new Point(63, 0);
            lblIcon1.Name = "lblIcon1";
            lblIcon1.Size = new Size(83, 57);
            lblIcon1.TabIndex = 2;
            lblIcon1.Text = "🏨";
            // 
            // lblTitle1
            // 
            lblTitle1.AutoSize = true;
            lblTitle1.Font = new Font("Vazirmatn ExtraLight", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle1.ForeColor = Color.FromArgb(31, 42, 68);
            lblTitle1.Location = new Point(38, 56);
            lblTitle1.Name = "lblTitle1";
            lblTitle1.Size = new Size(131, 32);
            lblTitle1.TabIndex = 1;
            lblTitle1.Text = "اتاق های خالی";
            // 
            // lblValue1
            // 
            lblValue1.AutoSize = true;
            lblValue1.Font = new Font("Vazirmatn ExtraLight", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValue1.ForeColor = Color.FromArgb(31, 42, 68);
            lblValue1.Location = new Point(55, 85);
            lblValue1.Name = "lblValue1";
            lblValue1.Size = new Size(91, 34);
            lblValue1.TabIndex = 0;
            lblValue1.Text = "عدد-128";
            // 
            // dgvReservations
            // 
            dgvReservations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservations.BackgroundColor = Color.FromArgb(244, 246, 250);
            dgvReservations.BorderStyle = BorderStyle.None;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservations.Dock = DockStyle.Fill;
            dgvReservations.Location = new Point(0, 207);
            dgvReservations.Name = "dgvReservations";
            dgvReservations.ReadOnly = true;
            dgvReservations.RowHeadersVisible = false;
            dgvReservations.RowHeadersWidth = 51;
            dgvReservations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReservations.Size = new Size(712, 219);
            dgvReservations.TabIndex = 6;
            // 
            // UcDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvReservations);
            Controls.Add(pnlStats);
            Controls.Add(panel1);
            Controls.Add(PanelWelcome);
            Name = "UcDashboard";
            Size = new Size(712, 426);
            PanelWelcome.ResumeLayout(false);
            PanelWelcome.PerformLayout();
            pnlStats.ResumeLayout(false);
            pnlCard4.ResumeLayout(false);
            pnlCard4.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel PanelWelcome;
        private Label lblSubtitle;
        private Label lblDate;
        private Label lblWelcome;
        private Panel panel1;
        private Panel pnlStats;
        private Panel pnlCard1;
        private Label lblValue1;
        private Label lblIcon1;
        private Label lblTitle1;
        private Label lblTitle2;
        private Panel pnlCard2;
        private Label lblIcon2;
        private Label lblValue2;
        private Panel pnlCard4;
        private Label lblValue4;
        private Label lblTitle4;
        private Label lblIcon4;
        private Panel panel2;
        private Label lblValue3;
        private Label lblTitle3;
        private Label lblIcon3;
        private DataGridView dgvReservations;
    }
}
