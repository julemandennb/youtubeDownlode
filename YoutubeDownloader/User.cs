using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace YoutubeDownloader
{
    internal class User
    {
        string path = "";

        public User()
        {
            path = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
        }

        public string GetSetpath
        {
            get { return path + "\\"; }
            set
            {

                path = value;
                Save();

            }
        }

        public User GetUser()
        {
            User user = new User();

            if (File.Exists("UserProfilInfo.json"))
            {
                string json = File.ReadAllText("UserProfilInfo.json");
                if(!string.IsNullOrEmpty(json))
                {
                    user = JsonSerializer.Deserialize<User>(json);
                }
            }

            return user;
        }


        public void Save()
        {
            
            File.WriteAllText("UserProfilInfo.json", JsonSerializer.Serialize(this));
        }

    }
}
