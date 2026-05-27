using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace 数据库增删改查练习36
{
    public partial class FrmAddCar : Form
    {
        private readonly String connectionString = @"Data Source = E:\SqLite\car.db;Version=3";
        private string _carImagePath = "";
        public int UpdateId;
        public FrmAddCar()
        {
            InitializeComponent();
        }
        private void FrmAddCar_Load(object sender, EventArgs e)
        {
            BindCboCarList();
            if (UpdateId > 0)
            {
                UpdateCar();
            }
           

        }
        /// <summary>
        /// 绑定车辆类型
        /// </summary>
        private void BindCboCarList()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                String sql = "select car_type_id,car_type_name from car_type";
                using (SQLiteDataAdapter dataAdapter = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable table = new DataTable(); //创建一个DataTable
                    dataAdapter.Fill(table);// 填充DataTable
                    DataRow dataRow = table.NewRow();//创建一个DataRow
                    dataRow["car_type_id"] = 0;// 设置ID为0
                    dataRow["car_type_name"] = "请选择车辆类型";
                    table.Rows.InsertAt(dataRow, 0);// 插入到DataTable的第一行
                    cboCarTypeId.DataSource = table;
                    cboCarTypeId.ValueMember = "car_type_id";
                    cboCarTypeId.DisplayMember = "car_type_name";
                }
            }
        }
        /// <summary>
        /// 修改车辆信息
        /// </summary>
        private void UpdateCar()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"select id, car_no, brand, car_type_id, buy_date, car_image_path from car where id=@UpdateId";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@UpdateId", UpdateId);                  
                        using (SQLiteDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtCarNo.Text = reader["car_no"].ToString();
                                txtBrand.Text = reader["brand"].ToString();
                                cboCarTypeId.SelectedValue = reader["car_type_id"];
                                dtpBuyDate.Value = Convert.ToDateTime(reader["buy_date"]);
                                _carImagePath = reader["car_image_path"].ToString(); // 这个需要加上
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("加载详情失败！\n" + ex.Message);
            }
        }
        /// <summary>
        /// 保存车辆信息
        /// </summary>
        private void btnSaveCar_Click(object sender, EventArgs e)
        {
            try
            {
                string carNo = txtCarNo.Text.Trim();
                string brand = txtBrand.Text.Trim();
                string carTypeId = cboCarTypeId.SelectedValue.ToString();
                string buyDate = dtpBuyDate.Value.ToString("yyyy-MM-dd");
                if (string.IsNullOrEmpty(carNo))
                {
                    MessageBox.Show("请输入车辆号");
                    return;
                }
                if (string.IsNullOrEmpty(brand))
                {
                    MessageBox.Show("请输入车辆品牌");
                    return;
                }
                if (carTypeId == "0")
                {
                    MessageBox.Show("请选择车辆类型");
                    return;
                }
                //新增的时候必须选择图片，修改的时候可以不选择图片
                if (UpdateId <= 0&&string.IsNullOrEmpty(_carImagePath))
                {
                    MessageBox.Show("请选择车辆图片");
                    return;
                }
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "";             
                    if (UpdateId > 0)
                    {
                        sql = @"update car set car_no=@carNo,brand=@brand,car_type_id=@carTypeId,buy_date=@buyDate,car_image_path=@carImagePath where id =@UpdateId";
                    }
                    else
                    {
                        sql = @"insert into car(car_no,brand,car_type_id,buy_date,car_image_path) values(@carNo,@brand,@carTypeId,@buyDate,@carImagePath)";
                    }
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@carNo", carNo);
                        cmd.Parameters.AddWithValue("@brand", brand);
                        cmd.Parameters.AddWithValue("@carTypeId", carTypeId);
                        cmd.Parameters.AddWithValue("@buyDate", buyDate);
                        cmd.Parameters.AddWithValue("@carImagePath", _carImagePath);
                        if(UpdateId > 0)
                        {
                            cmd.Parameters.AddWithValue("@UpdateId", UpdateId);
                        }
                        int rowNum = cmd.ExecuteNonQuery();
                        if (rowNum > 0)
                        {
                            string msg = UpdateId > 0 ? "修改成功" : "添加成功";
                            MessageBox.Show(msg);
                            // 设置 DialogResult 为 OK，方便主窗口捕获状态并刷新列表
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("保存失败");
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("发生异常，保存失败！\n" + ex.Message);
            }
        }

        private void btnCarImagePath_Click(object sender, EventArgs e)
        {
            string carImageImage = Path.Combine(Application.StartupPath, "carImage"); // 创建一个图片文件夹
            OpenFileDialog openFileDialog = new OpenFileDialog();
            DialogResult dialogResult = openFileDialog.ShowDialog();
            if (dialogResult == DialogResult.OK)
            {
                string selectedFilePath = openFileDialog.FileName; // 选择的完整路径
                if (!Directory.Exists(carImageImage))
                {
                    Directory.CreateDirectory(carImageImage);
                }
                string destinationFilePath = Path.Combine(carImageImage, Path.GetFileName(selectedFilePath)); // 目标文件路径
                File.Copy(selectedFilePath, destinationFilePath, true);
                _carImagePath = Path.Combine("carImage", Path.GetFileName(selectedFilePath));
            }
        }
    }
}
