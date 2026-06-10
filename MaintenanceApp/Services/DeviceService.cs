using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Services
{
    public class DeviceService
    {
        public bool IsMobile { get; set; }

        public void SetMobile(bool isMobile)
        {
            IsMobile = isMobile;
        }
    }
}
