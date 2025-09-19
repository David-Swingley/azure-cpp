using System.Collections.Generic;

namespace CPP.Frontend.Models.Files
{
    public class State
    {
        public string Abbr { get; set; }
        public string Name { get; set; }
        public List<string> StateRequirements { get; set; }
        public string RevisionDate { get; set; }
        public List<ExtraDownload> ExtraDownloads { get; set; } = new();
        public List<Notice> Notices { get; set; } = new();
        public List<Notice> FillIns { get; set; } = new();
        public List<Notice> RecommendedPostings { get; set; } = new();
    }

    public class ExtraDownload
    {
        public string Name { get; set; }
        public string Restriction { get; set; }
        public string PosterNum { get; set; }
    }

    public class Notice
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string DownloadLink { get; set; }
        public string PosterImage { get; set; }
        public List<string> StateItems { get; set; }
        public List<string> FederalItems { get; set; }
    }
}
