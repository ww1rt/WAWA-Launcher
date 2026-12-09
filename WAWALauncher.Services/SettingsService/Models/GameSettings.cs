using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace WAWALauncher.Services.SettingsService.Models
{
    internal class GameSettings
    {
        private string autoconnectTo;

        public bool UseFullscreen { get; set; } = false;
        public int WindowHeight { get; set; } = 400;
        public int WindowWidth { get; set; } = 845;
        public bool UseAutoconnect { get; set; } = false;
        public string AutoconnectTo { get => autoconnectTo; set => autoconnectTo = ValidateAddress(value) ? value : String.Empty; }

        private bool ValidateAddress(string connectionString)
        {
            if (!UseAutoconnect) return true;

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Empty connection string provided.");
            if (Uri.IsWellFormedUriString(connectionString, UriKind.Absolute))
                return true;
            if (IsValidIpPort(connectionString))
                return true;

            return false;
        }

        public static bool IsValidIpPort(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            var colonIndex = input.LastIndexOf(':');
            if (colonIndex <= 0 || colonIndex == input.Length - 1)
                return false;

            if (!IPAddress.TryParse(input[..colonIndex], out _))
                return false;

            return int.TryParse(input[(colonIndex + 1)..], out var port) && port is >= 1 and <= 65535;
        }
    }
}
