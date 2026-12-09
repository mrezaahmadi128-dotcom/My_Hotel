using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace HotelManagement_core.UserControls
{
    public partial class UcDashboard : UserControl
    {
        private readonly ReservationService _reservationService;
        public UcDashboard()
        {
            InitializeComponent();
            _reservationService = new ReservationService();
            LoadDashboardData();
        }

        private async void LoadDashboardData()
        {
            SetPersianDate();
            await LoadState();
            await LoadReservation();
        }
        private void SetPersianDate()
        {
            string[] weekDay = ["شنبه", "یکشنبه", "دوشنبه", "سه شنبه", "چهارشنبه", "پنجشنبه", "جمعه"];
            string[] months = ["فرودین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور", "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"];
            var date = new PersianCalendar();
            var now = DateTime.Now;
            var y = date.GetYear(now);
            var m = date.GetMonth(now);
            var d = date.GetDayOfMonth(now);
            var w = weekDay[((int)now.DayOfWeek + 1) % 7];
            var month = months[m - 1];
            lblDate.Text = $"{w} {d} {month} {y}";
        }

        private async Task LoadState()
        {
            var count=await _reservationService.GetReservationCountAsync();
            if(!count.Success)
            {
                MessageBox.Show(count.Message);
                return;
            }
            lblValue1.Text=count.Data.ToString();

            var totalPrice = await _reservationService.GetMonthlyReservAsync();
            if(!totalPrice.Success)
            {
                MessageBox.Show(totalPrice.Message);
                return ;
            }
            lblValue4.Text=totalPrice.Data.ToString();
        }

        private async Task LoadReservation()
        {
            var reserv=await _reservationService.GetUpComingReservationAsync();
            if(!reserv.Success)
            {
                MessageBox.Show(reserv.Message);
                return ;
            }
            if(reserv.Data.Count <= 0)
            {
                dgvReservations.Rows.Clear();
            }
            dgvReservations.DataSource = reserv.Data;
        }
        private async Task<decimal> 
        private void PanelWelcome_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
