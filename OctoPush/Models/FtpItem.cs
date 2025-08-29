// Models/FtpItem.cs
using System;

namespace OctoPush.Models
{
    public sealed class FtpItem
    {
        public string Name { get; set; }
        public bool IsDirectory { get; set; }
        public long? Size { get; set; }
        public DateTimeOffset? LastModified { get; set; }
    }
}
