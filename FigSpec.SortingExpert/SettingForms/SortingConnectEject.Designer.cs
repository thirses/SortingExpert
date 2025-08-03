
namespace FigSpec.SortingExpert.SettingForms
{
    partial class SortingConnectEject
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
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.chkTcpEnable = new DevExpress.XtraEditors.CheckEdit();
            this.btnClose = new FigSpec.SortingExpert.BaseControl.SortingBaseButton();
            this.panelControl2 = new DevExpress.XtraEditors.PanelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.btnGetIPAddress = new FigSpec.SortingExpert.BaseControl.SortingBaseButton();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.textIPPort = new DevExpress.XtraEditors.TextEdit();
            this.textIP = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chkTcpEnable.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).BeginInit();
            this.panelControl2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textIPPort.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIP.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.chkTcpEnable);
            this.panelControl1.Controls.Add(this.btnClose);
            this.panelControl1.Controls.Add(this.panelControl2);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(374, 229);
            this.panelControl1.TabIndex = 0;
            // 
            // chkTcpEnable
            // 
            this.chkTcpEnable.Location = new System.Drawing.Point(12, 24);
            this.chkTcpEnable.Name = "chkTcpEnable";
            this.chkTcpEnable.Properties.Caption = "与“实时吹气”通讯方式：TCP/IP";
            this.chkTcpEnable.Size = new System.Drawing.Size(350, 19);
            this.chkTcpEnable.TabIndex = 14;
            this.chkTcpEnable.CheckedChanged += new System.EventHandler(this.chkTcpEnable_CheckedChanged);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(257, 194);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(105, 23);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "确定";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelControl2
            // 
            this.panelControl2.Controls.Add(this.labelControl1);
            this.panelControl2.Controls.Add(this.btnGetIPAddress);
            this.panelControl2.Controls.Add(this.labelControl2);
            this.panelControl2.Controls.Add(this.textIPPort);
            this.panelControl2.Controls.Add(this.textIP);
            this.panelControl2.Location = new System.Drawing.Point(12, 59);
            this.panelControl2.Name = "panelControl2";
            this.panelControl2.Size = new System.Drawing.Size(350, 92);
            this.panelControl2.TabIndex = 11;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(23, 23);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(35, 14);
            this.labelControl1.TabIndex = 6;
            this.labelControl1.Text = "IP地址";
            // 
            // btnGetIPAddress
            // 
            this.btnGetIPAddress.Location = new System.Drawing.Point(92, 19);
            this.btnGetIPAddress.Name = "btnGetIPAddress";
            this.btnGetIPAddress.Size = new System.Drawing.Size(111, 23);
            this.btnGetIPAddress.TabIndex = 10;
            this.btnGetIPAddress.Text = "获取本机IP";
            this.btnGetIPAddress.Click += new System.EventHandler(this.btnGetIPAddress_Click);
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(23, 56);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(36, 14);
            this.labelControl2.TabIndex = 7;
            this.labelControl2.Text = "端口号";
            // 
            // textIPPort
            // 
            this.textIPPort.Location = new System.Drawing.Point(209, 53);
            this.textIPPort.Name = "textIPPort";
            this.textIPPort.Size = new System.Drawing.Size(136, 20);
            this.textIPPort.TabIndex = 9;
            // 
            // textIP
            // 
            this.textIP.Location = new System.Drawing.Point(209, 20);
            this.textIP.Name = "textIP";
            this.textIP.Size = new System.Drawing.Size(136, 20);
            this.textIP.TabIndex = 8;
            // 
            // SortingConnectEject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(374, 229);
            this.Controls.Add(this.panelControl1);
            this.LookAndFeel.SkinName = "Office 2010 Black";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Name = "SortingConnectEject";
            this.Text = "气吹程序连接设置";
            this.Load += new System.EventHandler(this.SortingConnectEject_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chkTcpEnable.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl2)).EndInit();
            this.panelControl2.ResumeLayout(false);
            this.panelControl2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textIPPort.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.textIP.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.PanelControl panelControl1;
        private BaseControl.SortingBaseButton btnGetIPAddress;
        private DevExpress.XtraEditors.TextEdit textIPPort;
        private DevExpress.XtraEditors.TextEdit textIP;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.PanelControl panelControl2;
        private BaseControl.SortingBaseButton btnClose;
        private DevExpress.XtraEditors.CheckEdit chkTcpEnable;
    }
}