using HotelManagement_core.UserControls;
using Models.DTOs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HotelManagement_core
{
    public partial class FrmMain : Form
    {
        private LoginResultDto _loginResultDto;
        private FrmLogin _frmLogin;
        public FrmMain()
        {
            InitializeComponent();
        }
        public FrmMain(LoginResultDto login, FrmLogin frmLogin)
        {
            InitializeComponent();
            _frmLogin = frmLogin;
            _loginResultDto = login;
            var uc = new UcDashboard();
            ShowPage(uc);
        }
        private void ShowPage(UserControl uc)
        {
            panelContent.Controls.Clear();
            panelContent.Controls.Add(uc);
            uc.Dock = DockStyle.Top;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            new FrmGuests().Show();
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FrmDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            //_frmLogin.Close();
        }

        private void PnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }
        private void MenuButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ResetMenuButtons();

            button.BackColor = ColorTranslator.FromHtml("#D6AD60");
            button.ForeColor = ColorTranslator.FromHtml("#202630");

            if (button == btnDashboard)
            {
                ShowPage(new UcDashboard());
            }

        }

        private void ResetMenuButtons()
        {
            var siderbarColor = ColorTranslator.FromHtml("#202630");
            var textColor = Color.White;

            btnDashboard.BackColor = siderbarColor;
            btnDashboard.ForeColor = textColor;

            btnGuests.BackColor = siderbarColor;
            btnGuests.ForeColor = textColor;

            btnReservs.BackColor = siderbarColor;
            btnReservs.ForeColor = textColor;

            btnRooms.BackColor = siderbarColor;
            btnRooms.ForeColor = textColor;
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result;
            var user = $"{_loginResultDto.FirstName} {_loginResultDto.LastName}";
           result= MessageBox.Show(
               $"از خروج مطمئن  هستید؟{user} اقا/خانم","پیام"
               ,MessageBoxButtons.YesNo
               ,MessageBoxIcon.Question
               ,MessageBoxDefaultButton.Button1
               );
            if (result == DialogResult.Yes)
            {
                _frmLogin.Show();
                this.Close();
            }
        }
    }
}
