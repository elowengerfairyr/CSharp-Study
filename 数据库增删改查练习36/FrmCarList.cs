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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace 数据库增删改查练习36

{
    public partial class FrmCarList : Form
    {
        private readonly String connectionString = @"Data Source = E:\SqLite\car.db;Version=3";
        public FrmCarList()
        {
            InitializeComponent();
        }
        /// <summary>
        /// 绑定车辆类型
        /// </summary>
        private void BindCobCarType()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string sql = "select car_type_id,car_type_name from car_type";
                using (SQLiteDataAdapter adapter = new SQLiteDataAdapter(sql, conn))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    DataRow dataRow = table.NewRow();
                    dataRow["car_type_id"] = 0;
                    dataRow["car_type_name"] = "全部";
                    table.Rows.InsertAt(dataRow, 0);
                    cboCarTypeId.DataSource = table;
                    cboCarTypeId.ValueMember = "car_type_id";
                    cboCarTypeId.DisplayMember = "car_type_name";
                }
            }
        }
        /// <summary>
        /// 绑定车辆列表
        /// </summary>
        private void BindCarList()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                lvCarList.Items.Clear();
                conn.Open();
                // 因为要显示车辆名称，所以要关联车辆类型表
                string sql = "select c.id,car_no,brand,t.car_type_name,buy_date,car_image_path from car c inner join car_type t on c.car_type_id=t.car_type_id where 1=1";
                // MessageBox.Show("选中的值："+cboCarTypeId.SelectedValue);
                if (cboCarTypeId.SelectedIndex > 0)
                {
                    sql += " and c.car_type_id=@carTypeId"; // 只有选择类型的时候才加条件
                }
                using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                {
                    if (cboCarTypeId.SelectedIndex > 0)
                    {
                        cmd.Parameters.AddWithValue("@carTypeId", cboCarTypeId.SelectedValue);
                    }
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            ListViewItem listViewItem = new ListViewItem(reader["car_no"].ToString());
                            listViewItem.Tag = reader["id"];
                            listViewItem.SubItems.Add(reader["brand"].ToString());
                            listViewItem.SubItems.Add(reader["car_type_name"].ToString());
                            listViewItem.SubItems.Add(reader["buy_date"].ToString());
                            listViewItem.ToolTipText = reader["car_image_path"].ToString();
                            lvCarList.Items.Add(listViewItem);
                        }
                    }
                }
            }
        }
        private void FrmCarList_Load(object sender, EventArgs e)
        {
            BindCobCarType();
            BindCarList();
        }
        /// <summary>
        /// 查询
        /// </summary>
        private void btnCarTypeId_Click(object sender, EventArgs e)
        {
            BindCarList();
        }
        /// <summary>
        /// 重置
        /// </summary>
        private void btnResetCarTypeId_Click(object sender, EventArgs e)
        {
            cboCarTypeId.SelectedIndex = 0;
            BindCarList();
        }
        /// <summary>
        /// 删除
        /// </summary>
        private void tsmiDel_Click(object sender, EventArgs e)
        {

            try
            {
                if (lvCarList.SelectedItems.Count == 0)
                {
                    MessageBox.Show("请选择要删除的行");
                    return;
                }
                // 增加删除确认这个是一定要加的
                if (MessageBox.Show("您确定要删除选中的车辆记录吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                using (SQLiteConnection conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    string sql = "delete from car where id = @id";
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", lvCarList.SelectedItems[0].Tag);
                        int rowNum = cmd.ExecuteNonQuery();
                        if (rowNum > 0)
                        {
                            MessageBox.Show("删除成功");
                            BindCarList();
                        }
                        else
                        {
                            MessageBox.Show("删除失败");
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }
        /// <summary>
        /// 详情
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void tsmiDetai_Click(object sender, EventArgs e)
        {
            try
            {
                if (lvCarList.SelectedItems.Count == 0)
                {
                    MessageBox.Show("请选择要查看的行");
                    return;
                }
                int id = Convert.ToInt32(lvCarList.SelectedItems[0].Tag);
                FrmAddCar frmAddCar = new FrmAddCar();
                frmAddCar.UpdateId = id;
                // 如果弹窗返回的结果是 OK, 则说明用户点击了保存按钮
                if (frmAddCar.ShowDialog() == DialogResult.OK)
                {
                    BindCarList();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lvCarList_SelectedIndexChanged(object sender, EventArgs e)
        {
            picCar.Image = null;
            if (lvCarList.SelectedItems.Count > 0)
            {
                string imgPath = lvCarList.SelectedItems[0].ToolTipText;
                // MessageBox.Show(imgPath);
                if (!string.IsNullOrEmpty(imgPath))
                {
                    string fullPath = Path.Combine(Application.StartupPath, imgPath);

                    if (File.Exists(fullPath))
                    {
                        using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                        {
                            picCar.Image = Image.FromStream(fs);
                           
                        }
                    }
                }
            }
        }
    }
}
