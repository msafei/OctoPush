namespace OctoPush.Models
{
    public class CloudItem
    {
        public string Name { get; set; }
        public string Href { get; set; }           // path penuh dari server (encoded)
        public string RelativePath { get; set; }   // path relatif dari RootPath
        public bool IsDirectory { get; set; }
        public long? Size { get; set; }            // bytes (null untuk folder)
        public string ContentType { get; set; }
        public System.DateTimeOffset? LastModified { get; set; }
    }
}
