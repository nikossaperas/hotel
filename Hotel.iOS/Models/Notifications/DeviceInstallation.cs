using System;
using Newtonsoft.Json;

namespace Hotel.iOS.Models.Notifications
{
    public class DeviceInstallation
    {
        public string InstallationId { get; set; }

        public string Platform { get; set; }

        public string PushChannel { get; set; }

        public List<string> Tags { get; set; } = new List<string>();
    }
}

