using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeDownloader.Model
{
    internal class FileError(string? ErrorText, string? ErrorType, string? FileName)
    {
        public string? ErrorText { get;} = ErrorText;

        public string? ErrorType { get;} = ErrorType;

        public string? FileName { get;} = FileName;
    }
}
