using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace NDMS
{
    public partial class Form1 : Form
    {
        private DeviceManager manager = new DeviceManager();

        public Form1()
        {
            InitializeComponent();

            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            ThemeEngine.Apply(this);

            LoadData();
        }

        private void LoadData(IEnumerable<Device> devices = null)
        {
            if (devices == null) devices = manager.GetAllDevices();

            dgvDevices.DataSource = null;
            dgvDevices.DataSource = devices.Select(d => new
            {
                ID = d.ID,
                Name = d.Name,
                IP_MAC = (d is Router r) ? r.IPAddress : (d is Switch s) ? s.MacAddress : (d is PC p) ? p.IPAddress : "",
                Type = d.Type,
                Status = d.Status
            }).ToList();
        }

        private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (cmbFilter.SelectedItem == null) return;

            string selectedType = cmbFilter.SelectedItem.ToString();
            var allDevices = manager.GetAllDevices();

            if (selectedType == "All")
            {
                LoadData(allDevices);
            }
            else
            {
                var filteredList = allDevices.Where(d => d.Type.ToString() == selectedType).ToList();
                LoadData(filteredList);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void txtIpMac_TextChanged(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void groupBox1_Enter_1(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FrmDevice frm = new FrmDevice();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                manager.AddDevice(frm.DeviceResult);
                LoadData();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text;
            LoadData(manager.SearchDevice(keyword));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDevices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a device from the table first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this device?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            try
            {
                string id = dgvDevices.SelectedRows[0].Cells["ID"].Value.ToString();
                manager.DeleteDevice(id);
                LoadData();
                MessageBox.Show("Device deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDevices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a device from the table first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string id = dgvDevices.SelectedRows[0].Cells["ID"].Value.ToString();
                var deviceToEdit = manager.GetAllDevices().FirstOrDefault(d => d.ID == id);

                if (deviceToEdit != null)
                {
                    FrmDevice frm = new FrmDevice(deviceToEdit);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        manager.EditDevice(id, frm.DeviceResult.Name, frm.DeviceResult.Status);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV files (*.csv)|*.csv";
            saveFileDialog.Title = "Save Devices Report";
            saveFileDialog.FileName = "NetworkDevices.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        writer.WriteLine("ID,Name,IP/MAC,Type,Status");

                        foreach (var device in manager.GetAllDevices())
                        {
                            string ipMac = "";
                            if (device is Router r) ipMac = r.IPAddress;
                            else if (device is Switch s) ipMac = s.MacAddress;
                            else if (device is PC p) ipMac = p.IPAddress;

                            writer.WriteLine($"{device.ID},{device.Name},{ipMac},{device.Type},{device.Status}");
                        }
                    }

                    MessageBox.Show("Data exported successfully to CSV!", "Export Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while exporting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}