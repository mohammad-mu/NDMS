using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace NDMS
{
    public partial class FrmDevice : Form
    {
        public Device DeviceResult { get; private set; }

        public FrmDevice()
        {
            InitializeComponent();
            ThemeEngine.Apply(this);
        }

        public FrmDevice(Device device) : this()
        {
            txtID.Text = device.ID;
            txtID.ReadOnly = true;
            txtName.Text = device.Name;
            cmbStatus.SelectedItem = device.Status.ToString();
            cmbType.SelectedItem = device.Type.ToString();
            cmbType.Enabled = false;

            if (device is Router r) txtIpMac.Text = r.IPAddress;
            else if (device is Switch s) txtIpMac.Text = s.MacAddress;
            else if (device is PC p) txtIpMac.Text = p.IPAddress;
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtName.Text) ||
                cmbType.SelectedItem == null ||
                cmbStatus.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtIpMac.Text))
            {
                MessageBox.Show("Please fill all fields!", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string id = txtID.Text;
                string name = txtName.Text;
                string ipMac = txtIpMac.Text;

                DeviceType type = (DeviceType)Enum.Parse(typeof(DeviceType), cmbType.SelectedItem.ToString());
                DeviceStatus status = (DeviceStatus)Enum.Parse(typeof(DeviceStatus), cmbStatus.SelectedItem.ToString());

                if (type == DeviceType.Router)
                    DeviceResult = new Router(id, name, status, ipMac);
                else if (type == DeviceType.Switch)
                    DeviceResult = new Switch(id, name, status, ipMac);
                else if (type == DeviceType.PC)
                    DeviceResult = new PC(id, name, status, ipMac);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}