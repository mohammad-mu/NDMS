using System.Text.Json.Serialization;

namespace NDMS
{
    [JsonDerivedType(typeof(Router), "Router")]
    [JsonDerivedType(typeof(Switch), "Switch")]
    [JsonDerivedType(typeof(PC), "PC")]
    public abstract class Device
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public DeviceType Type { get; set; }
        public DeviceStatus Status { get; set; }

        public Device(string id, string name, DeviceType type, DeviceStatus status)
        {
            ID = id;
            Name = name;
            Type = type;
            Status = status;
        }
    }
}