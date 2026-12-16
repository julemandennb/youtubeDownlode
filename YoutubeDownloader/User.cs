
using System;
using System.IO;
using System.Text.Json;

namespace YoutubeDownloader
{
    internal class User
    {
        private string path = "";

        private static readonly string UserFile =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "YoutubeDownloader",
                "UserProfilInfo.json"
            );

        public User()
        {
            path = Environment.GetFolderPath(
                Environment.SpecialFolder.MyVideos);
        }

        public string GetSetpath
        {
            get
            {
                return path.TrimEnd('\\', '/') +
                       Path.DirectorySeparatorChar;
            }
            set
            {
                path = value.TrimEnd('\\', '/');
                Save();
            }
        }

        public User GetUser()
        {
            if (!File.Exists(UserFile))
                return new User();

            string json = File.ReadAllText(UserFile);

            if (string.IsNullOrWhiteSpace(json))
                return new User();

            return JsonSerializer.Deserialize<User>(json)
                   ?? new User();
        }

        public void Save()
        {
            string? directory = Path.GetDirectoryName(UserFile);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(
                UserFile,
                JsonSerializer.Serialize(this)
            );
        }
    }
}
