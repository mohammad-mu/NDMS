using System;

namespace NDMS
{
   
    public class Router : Device
    {
        public string IPAddress { get; set; }

        public Router(string id, string name, DeviceStatus status, string ipAddress)
            : base(id, name, DeviceType.Router, status)
        {
            IPAddress = ipAddress;
        }
    }

    public class Switch : Device
    {
        public string MacAddress { get; set; }

        public Switch(string id, string name, DeviceStatus status, string macAddress)
            : base(id, name, DeviceType.Switch, status)
        {
            MacAddress = macAddress;
        }
    }

    public class PC : Device
    {
        public string IPAddress { get; set; }

        public PC(string id, string name, DeviceStatus status, string ipAddress)
            : base(id, name, DeviceType.PC, status)
        {
            IPAddress = ipAddress;
        }
    }
}