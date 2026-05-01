using System;
using System.Collections.Generic;
using System.Linq;

namespace NDMS
{
    public class DeviceManager
    {
        private List<Device> deviceList;
        private FileService fileService;

        public DeviceManager()
        {
            fileService = new FileService();
            deviceList = fileService.LoadFromFile();
        }

        public void AddDevice(Device newDevice)
        {
            if (deviceList.Any(d => d.ID == newDevice.ID))
            {
                throw new Exception("Error: Device ID already exists in the system!");
            }
            deviceList.Add(newDevice);
            fileService.SaveToFile(deviceList);
        }

        public List<Device> GetAllDevices()
        {
            return deviceList.ToList();
        }

        public void DeleteDevice(string id)
        {
            var device = deviceList.FirstOrDefault(d => d.ID == id);
            if (device != null)
            {
                deviceList.Remove(device);
                fileService.SaveToFile(deviceList);
            }
            else
            {
                throw new Exception("Error: Device not found!");
            }
        }

        public void EditDevice(string id, string newName, DeviceStatus newStatus)
        {
            var device = deviceList.FirstOrDefault(d => d.ID == id);
            if (device != null)
            {
                device.Name = newName;
                device.Status = newStatus;
                fileService.SaveToFile(deviceList);
            }
            else
            {
                throw new Exception("Error: Device not found!");
            }
        }

        public List<Device> SearchDevice(string searchText)
        {
            return deviceList.Where(d =>
                d.ID.Contains(searchText) ||
                d.Name.ToLower().Contains(searchText.ToLower())).ToList();
        }
    }
}