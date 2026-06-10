using System;
using System.Collections.Generic;
using System.Text;

namespace MaintenanceApp.Services
{
    public class DeviceService
    {
        private bool _isMobile;

        public bool IsMobile
        {
            get => _isMobile;
            private set
            {
                if (_isMobile != value)
                {
                    _isMobile = value;
                    OnMobileChanged?.Invoke();
                }
            }
        }

        public event Action? OnMobileChanged;

        public void SetMobile(bool isMobile)
        {
            IsMobile = isMobile;
        }
    }
}
