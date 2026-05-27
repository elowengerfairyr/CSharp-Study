using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 数据库增删改查练习36
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }
        private void ShowTimer()
        {
            this.lblTimer.Text = "当前时间："+DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        private void FrmMain_Load(object sender, EventArgs e)
        {
            ShowTimer();
            this.msDate.Start();
        }
        private void msDate_Tick(object sender, EventArgs e)
        {
            ShowTimer();
        }
        private void tsmiCarAdd_Click(object sender, EventArgs e)
        {
            FrmAddCar frmAddCar = new FrmAddCar();
            frmAddCar.ShowDialog();
        }

        private void tsmiAddList_Click(object sender, EventArgs e)
        {
            FrmCarList frmCarList = new FrmCarList();
            frmCarList.ShowDialog();
        }
    }
}
