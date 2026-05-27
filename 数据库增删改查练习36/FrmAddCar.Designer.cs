namespace 数据库增删改查练习36
{
    partial class FrmAddCar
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
            this.lblCarNo = new System.Windows.Forms.Label();
            this.labBrand = new System.Windows.Forms.Label();
            this.lblCarTypeId = new System.Windows.Forms.Label();
            this.lblBuyDate = new System.Windows.Forms.Label();
            this.txtCarNo = new System.Windows.Forms.TextBox();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.cboCarTypeId = new System.Windows.Forms.ComboBox();
            this.dtpBuyDate = new System.Windows.Forms.DateTimePicker();
            this.btnCloseCar = new System.Windows.Forms.Button();
            this.btnSaveCar = new System.Windows.Forms.Button();
            this.labCarImagePath = new System.Windows.Forms.Label();
            this.btnCarImagePath = new System.Windows.Forms.Button();
            this.opdCarImagePath = new System.Windows.Forms.OpenFileDialog();
            this.SuspendLayout();
            // 
            // lblCarNo
            // 
            this.lblCarNo.AutoSize = true;
            this.lblCarNo.Location = new System.Drawing.Point(115, 64);
            this.lblCarNo.Name = "lblCarNo";
            this.lblCarNo.Size = new System.Drawing.Size(67, 15);
            this.lblCarNo.TabIndex = 0;
            this.lblCarNo.Text = "车牌号：";
            // 
            // labBrand
            // 
            this.labBrand.AutoSize = true;
            this.labBrand.Location = new System.Drawing.Point(115, 111);
            this.labBrand.Name = "labBrand";
            this.labBrand.Size = new System.Drawing.Size(82, 15);
            this.labBrand.TabIndex = 1;
            this.labBrand.Text = "车辆品牌：";
            // 
            // lblCarTypeId
            // 
            this.lblCarTypeId.AutoSize = true;
            this.lblCarTypeId.Location = new System.Drawing.Point(115, 158);
            this.lblCarTypeId.Name = "lblCarTypeId";
            this.lblCarTypeId.Size = new System.Drawing.Size(82, 15);
            this.lblCarTypeId.TabIndex = 2;
            this.lblCarTypeId.Text = "车辆类型：";
            // 
            // lblBuyDate
            // 
            this.lblBuyDate.AutoSize = true;
            this.lblBuyDate.Location = new System.Drawing.Point(115, 205);
            this.lblBuyDate.Name = "lblBuyDate";
            this.lblBuyDate.Size = new System.Drawing.Size(82, 15);
            this.lblBuyDate.TabIndex = 3;
            this.lblBuyDate.Text = "购买日期：";
            // 
            // txtCarNo
            // 
            this.txtCarNo.Location = new System.Drawing.Point(242, 64);
            this.txtCarNo.Name = "txtCarNo";
            this.txtCarNo.Size = new System.Drawing.Size(235, 25);
            this.txtCarNo.TabIndex = 4;
            // 
            // txtBrand
            // 
            this.txtBrand.Location = new System.Drawing.Point(242, 111);
            this.txtBrand.Name = "txtBrand";
            this.txtBrand.Size = new System.Drawing.Size(235, 25);
            this.txtBrand.TabIndex = 5;
            // 
            // cboCarTypeId
            // 
            this.cboCarTypeId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCarTypeId.FormattingEnabled = true;
            this.cboCarTypeId.Location = new System.Drawing.Point(242, 158);
            this.cboCarTypeId.Name = "cboCarTypeId";
            this.cboCarTypeId.Size = new System.Drawing.Size(235, 23);
            this.cboCarTypeId.TabIndex = 6;
            // 
            // dtpBuyDate
            // 
            this.dtpBuyDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            this.dtpBuyDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBuyDate.Location = new System.Drawing.Point(242, 205);
            this.dtpBuyDate.Name = "dtpBuyDate";
            this.dtpBuyDate.Size = new System.Drawing.Size(235, 25);
            this.dtpBuyDate.TabIndex = 7;
            // 
            // btnCloseCar
            // 
            this.btnCloseCar.Location = new System.Drawing.Point(402, 337);
            this.btnCloseCar.Name = "btnCloseCar";
            this.btnCloseCar.Size = new System.Drawing.Size(75, 23);
            this.btnCloseCar.TabIndex = 8;
            this.btnCloseCar.Text = "关闭";
            this.btnCloseCar.UseVisualStyleBackColor = true;
            // 
            // btnSaveCar
            // 
            this.btnSaveCar.Location = new System.Drawing.Point(242, 337);
            this.btnSaveCar.Name = "btnSaveCar";
            this.btnSaveCar.Size = new System.Drawing.Size(75, 23);
            this.btnSaveCar.TabIndex = 9;
            this.btnSaveCar.Text = "保存";
            this.btnSaveCar.UseVisualStyleBackColor = true;
            this.btnSaveCar.Click += new System.EventHandler(this.btnSaveCar_Click);
            // 
            // labCarImagePath
            // 
            this.labCarImagePath.AutoSize = true;
            this.labCarImagePath.Location = new System.Drawing.Point(115, 264);
            this.labCarImagePath.Name = "labCarImagePath";
            this.labCarImagePath.Size = new System.Drawing.Size(82, 15);
            this.labCarImagePath.TabIndex = 10;
            this.labCarImagePath.Text = "上传图片：";
            // 
            // btnCarImagePath
            // 
            this.btnCarImagePath.Location = new System.Drawing.Point(242, 255);
            this.btnCarImagePath.Name = "btnCarImagePath";
            this.btnCarImagePath.Size = new System.Drawing.Size(75, 23);
            this.btnCarImagePath.TabIndex = 11;
            this.btnCarImagePath.Text = "上传";
            this.btnCarImagePath.UseVisualStyleBackColor = true;
            this.btnCarImagePath.Click += new System.EventHandler(this.btnCarImagePath_Click);
            // 
            // opdCarImagePath
            // 
            this.opdCarImagePath.FileName = "openFileDialog1";
            // 
            // FrmAddCar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnCarImagePath);
            this.Controls.Add(this.labCarImagePath);
            this.Controls.Add(this.btnSaveCar);
            this.Controls.Add(this.btnCloseCar);
            this.Controls.Add(this.dtpBuyDate);
            this.Controls.Add(this.cboCarTypeId);
            this.Controls.Add(this.txtBrand);
            this.Controls.Add(this.txtCarNo);
            this.Controls.Add(this.lblBuyDate);
            this.Controls.Add(this.lblCarTypeId);
            this.Controls.Add(this.labBrand);
            this.Controls.Add(this.lblCarNo);
            this.Name = "FrmAddCar";
            this.Text = "车辆新增信息";
            this.Load += new System.EventHandler(this.FrmAddCar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCarNo;
        private System.Windows.Forms.Label labBrand;
        private System.Windows.Forms.Label lblCarTypeId;
        private System.Windows.Forms.Label lblBuyDate;
        private System.Windows.Forms.TextBox txtCarNo;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.ComboBox cboCarTypeId;
        private System.Windows.Forms.DateTimePicker dtpBuyDate;
        private System.Windows.Forms.Button btnCloseCar;
        private System.Windows.Forms.Button btnSaveCar;
        private System.Windows.Forms.Label labCarImagePath;
        private System.Windows.Forms.Button btnCarImagePath;
        private System.Windows.Forms.OpenFileDialog opdCarImagePath;
    }
}