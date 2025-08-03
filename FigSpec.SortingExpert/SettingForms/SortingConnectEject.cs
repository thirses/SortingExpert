using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FigSpec.SortingExpert.SettingForms
{
    public partial class SortingConnectEject : BaseFormSetting
    {
        public Action<String, String> changeIPAddress;
        public SortingConnectEject()
        {
            InitializeComponent();
        }

        private void SortingConnectEject_Load(object sender, EventArgs e)
        {
            var setting = GlobalSettings.ApplySetting;
            chkTcpEnable.Checked = setting.TcpConnectEnable;
            textIP.Text = setting.ServerIp;
            textIPPort.Text = setting.ServerPort;
            chkTcpEnable_CheckedChanged(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var appset = GlobalSettings.ApplySetting;
            if (appset.ServerIp != textIP.Text || appset.ServerPort != textIPPort.Text)
            {
                appset.ServerIp = textIP.Text;
                appset.ServerPort = textIPPort.Text;
                changeIPAddress?.Invoke(appset.ServerIp, appset.ServerPort);
            }
            appset.ServerIp = textIP.Text;
            appset.ServerPort = textIPPort.Text;
            appset.TcpConnectEnable = chkTcpEnable.Checked;
            GlobalSettings.ApplySetting = appset;
            this.Close();
        }

        private void chkTcpEnable_CheckedChanged(object sender, EventArgs e)
        {
            panelControl2.Enabled = chkTcpEnable.Checked;
        }

        private void btnGetIPAddress_Click(object sender, EventArgs e)
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork) 
                {
                    textIP.Text = ip.ToString();
                    break;
                }
            }
        }
    }
}
