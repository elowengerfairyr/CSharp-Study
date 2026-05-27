namespace 数据库增删改查练习36
{
    partial class FrmCarList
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
            this.label1 = new System.Windows.Forms.Label();
            this.cboCarTypeId = new System.Windows.Forms.ComboBox();
            this.btnCarTypeId = new System.Windows.Forms.Button();
            this.lvCarList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiDel = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDetai = new System.Windows.Forms.ToolStripMenuItem();
            this.btnResetCarTypeId = new System.Windows.Forms.Button();
            this.picCar = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(177, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "车辆类型";
            // 
            // cboCarTypeId
            // 
            this.cboCarTypeId.FormattingEnabled = true;
            this.cboCarTypeId.Location = new System.Drawing.Point(275, 40);
            this.cboCarTypeId.Name = "cboCarTypeId";
            this.cboCarTypeId.Size = new System.Drawing.Size(149, 23);
            this.cboCarTypeId.TabIndex = 1;
            // 
            // btnCarTypeId
            // 
            this.btnCarTypeId.Location = new System.Drawing.Point(461, 40);
            this.btnCarTypeId.Name = "btnCarTypeId";
            this.btnCarTypeId.Size = new System.Drawing.Size(75, 23);
            this.btnCarTypeId.TabIndex = 2;
            this.btnCarTypeId.Text = "查询";
            this.btnCarTypeId.UseVisualStyleBackColor = true;
            this.btnCarTypeId.Click += new System.EventHandler(this.btnCarTypeId_Click);
            // 
            // lvCarList
            // 
            this.lvCarList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lvCarList.ContextMenuStrip = this.contextMenuStrip1;
            this.lvCarList.FullRowSelect = true;
            this.lvCarList.HideSelection = false;
            this.lvCarList.Location = new System.Drawing.Point(85, 131);
            this.lvCarList.MultiSelect = false;
            this.lvCarList.Name = "lvCarList";
            this.lvCarList.Size = new System.Drawing.Size(650, 166);
            this.lvCarList.TabIndex = 3;
            this.lvCarList.UseCompatibleStateImageBehavior = false;
            this.lvCarList.View = System.Windows.Forms.View.Details;
            this.lvCarList.SelectedIndexChanged += new System.EventHandler(this.lvCarList_SelectedIndexChanged);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "车牌号";
            this.columnHeader1.Width = 100;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "品牌";
            this.columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "品牌类型";
            this.columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "购买日期";
            this.columnHeader4.Width = 100;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiDel,
            this.tsmiDetai});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(109, 52);
            // 
            // tsmiDel
            // 
            this.tsmiDel.Name = "tsmiDel";
            this.tsmiDel.Size = new System.Drawing.Size(108, 24);
            this.tsmiDel.Text = "删除";
            this.tsmiDel.Click += new System.EventHandler(this.tsmiDel_Click);
            // 
            // tsmiDetai
            // 
            this.tsmiDetai.Name = "tsmiDetai";
            this.tsmiDetai.Size = new System.Drawing.Size(108, 24);
            this.tsmiDetai.Text = "详情";
            this.tsmiDetai.Click += new System.EventHandler(this.tsmiDetai_Click);
            // 
            // btnResetCarTypeId
            // 
            this.btnResetCarTypeId.Location = new System.Drawing.Point(557, 39);
            this.btnResetCarTypeId.Name = "btnResetCarTypeId";
            this.btnResetCarTypeId.Size = new System.Drawing.Size(75, 23);
            this.btnResetCarTypeId.TabIndex = 5;
            this.btnResetCarTypeId.TabStop = false;
            this.btnResetCarTypeId.Text = "重置";
            this.btnResetCarTypeId.UseVisualStyleBackColor = true;
            this.btnResetCarTypeId.Click += new System.EventHandler(this.btnResetCarTypeId_Click);
            // 
            // picCar
            // 
            this.picCar.Location = new System.Drawing.Point(213, 381);
            this.picCar.Name = "picCar";
            this.picCar.Size = new System.Drawing.Size(100, 50);
            this.picCar.TabIndex = 6;
            this.picCar.TabStop = false;
            // 
            // FrmCarList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picCar);
            this.Controls.Add(this.btnResetCarTypeId);
            this.Controls.Add(this.lvCarList);
            this.Controls.Add(this.btnCarTypeId);
            this.Controls.Add(this.cboCarTypeId);
            this.Controls.Add(this.label1);
            this.Name = "FrmCarList";
            this.Text = "车辆信息列表";
            this.Load += new System.EventHandler(this.FrmCarList_Load);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cboCarTypeId;
        private System.Windows.Forms.Button btnCarTypeId;
        private System.Windows.Forms.ListView lvCarList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button btnResetCarTypeId;
        private System.Windows.Forms.ToolStripMenuItem tsmiDel;
        private System.Windows.Forms.ToolStripMenuItem tsmiDetai;
        private System.Windows.Forms.PictureBox picCar;
    }
}