using System;

namespace OctoPush.Helpers
{
    public static class SizeFormatter
    {
        public static string Humanize(long? bytes)
        {
            if (bytes == null) return "-";
            double b = bytes.Value;
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            int i = 0;
            while (b >= 1024 && i < units.Length - 1) { b /= 1024; i++; }
            return $"{b:0.##} {units[i]}";
        }
    }
}
