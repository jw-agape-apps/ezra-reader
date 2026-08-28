namespace AgapeApps.EzraReader.Publications.Models;

public class PubMediaResponse
{
    public string PubName { get; set; }
    public string ParentPubName { get; set; }
    public int? Booknum { get; set; }
    public string Pub { get; set; }
    public string Issue { get; set; }
    public string FormattedDate { get; set; }
    public List<string> Fileformat { get; set; }
    public int? Track { get; set; }
    public string Specialty { get; set; }
    public PubImage PubImage { get; set; }
    public Dictionary<string, Language> Languages { get; set; }
    public Dictionary<string, LanguageFiles> Files { get; set; }
}

public class PubImage
{
    public string Url { get; set; }
    public string ModifiedDatetime { get; set; }
    public string Checksum { get; set; }
}

public class Language
{
    public string Name { get; set; }
    public string Direction { get; set; }
    public string Locale { get; set; }
    public string Script { get; set; }
}

public class LanguageFiles
{
    public List<FileEntry> EPUB { get; set; }
}

public class FileEntry
{
    public string Title { get; set; }
    public FileData File { get; set; }
    public int Filesize { get; set; }
    public TrackImage TrackImage { get; set; }
    public object Markers { get; set; }
    public string Label { get; set; }
    public int Track { get; set; }
    public bool HasTrack { get; set; }
    public string Pub { get; set; }
    public int Docid { get; set; }
    public int Booknum { get; set; }
    public string Mimetype { get; set; }
    public string Edition { get; set; }
    public string EditionDescr { get; set; }
    public string Format { get; set; }
    public string FormatDescr { get; set; }
    public string Specialty { get; set; }
    public string SpecialtyDescr { get; set; }
    public bool Subtitled { get; set; }
    public int FrameWidth { get; set; }
    public int FrameHeight { get; set; }
    public int FrameRate { get; set; }
    public int Duration { get; set; }
    public int BitRate { get; set; }
}

public class FileData
{
    public string Url { get; set; }
    public string Stream { get; set; }
    public string ModifiedDatetime { get; set; }
    public string Checksum { get; set; }
}

public class TrackImage
{
    public string Url { get; set; }
    public string ModifiedDatetime { get; set; }
    public string Checksum { get; set; }
}
