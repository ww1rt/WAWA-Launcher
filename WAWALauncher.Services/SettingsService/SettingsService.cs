using Serilog;
using System;
using System.Collections.Generic;
using System.Text;

namespace WAWALauncher.Services.SettingsService
{
    public class SettingsService
    {
        public async Task ReadSettings() 
        {
            Log.Information("Attemption to read settings.");
            throw new NotImplementedException();
        }

        public async Task UpdateSetting(string key, string value)
        {
            Log.Information($"Attempting to write setting {key}: {value}");
            throw new NotImplementedException();
        }

        public async Task ReadSettingsGroup()
        {

        }
    }
}
