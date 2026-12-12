using CheckUpdate;
using Microsoft.WindowsAPICodePack.Dialogs;
using Newtonsoft.Json;
using Profil;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Converter;

namespace youtubeDownlode
{
    public partial class Form1 : Form
    {
        private User user;
        private YoutubeClient youtube;
        private int ListNr = 0;
        private int IsOn = 0;
        private UpdataCheck UpdataCheck;

        public Form1()
        {
            InitializeComponent();

            var handler = new HttpClientHandler();
            var httpClient = new HttpClient(handler, true);
            handler.UseCookies = false;

            youtube = new YoutubeClient(httpClient);
            //youtube = new YoutubeClient();

            user = new User().GetUser();

            this.labelPAHT.Text = user.GetSetpath;

            this.labelVR.Text = "VR:" +ProductVersion.ToString();

            this.UpdataCheck = new UpdataCheck("youtubeDownlode", "julemandennb", "youtubeDownlode");

            this.lastReleases();
        }



        private async void lastReleases()
        {
            ReleaseObj releaseObj =  await this.UpdataCheck.lastReleases();

            int onlineVR = Convert.ToInt32(releaseObj.Name.Replace(".", "").Replace(",", ""));

            int localVR = Convert.ToInt32(ProductVersion.ToString().Replace(".", "").Replace(",", ""));

            if(onlineVR > localVR)
            {
                if (MessageBox.Show("Vil du hent den nu", "ny Updata", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(releaseObj.HtmlUrl);
                }

            }

        }



        private void NullStil()
        {
            this.listBoxVideo.Items.Clear();
            ListNr = 0;
            IsOn = 0;

        }

        private void buttonVideo_Click(object sender, EventArgs e)
        {
            this.NullStil();
            if (this.textBoxUrl.Text.Length > 0)
            {
                ListNr = 1;
                _ = GetInfoAsync(this.textBoxUrl.Text);
            }
        }

        private void buttonPlayList_Click(object sender, EventArgs e)
        {
            this.NullStil();
            if (this.textBoxUrl.Text.Length > 0)
                _ = GetInfoPlayList();
        }

        private async Task GetInfoPlayList()
        {
            var playlist = await youtube.Playlists.GetVideosAsync(this.textBoxUrl.Text);
            ListNr = playlist.Count-1;

            foreach(var video in playlist)
            {
                _ = GetInfoAsync(video.Url);
            }
        }

        private async Task GetInfoAsync(string url)
        {
            try
            {
                this.loadingText.Visible = true;

                var video = await youtube.Videos.GetAsync(url);
                string name = video.Title;
                name = name.Replace(" ", "_").Replace(":", "").Replace("|", "").Replace("*", "").Replace("/", "").Replace(@"\", "").Replace("\"", "").Replace("'", "");

                getVideo(url, name);
            } catch(Exception ex)
            {
                System.IO.File.WriteAllText(user.GetSetpath +"errorYotube.txt", ex.ToString());
                this.listBoxVideo.Items.Add("Error");
                this.loadingText.Visible = false;
            }
        }

        private async void getVideo(string url,string name)
        {

            try
            {


                await youtube.Videos.DownloadAsync(url, user.GetSetpath + name + FileType);

                this.listBoxVideo.Items.Add(name + " Done");

            }
            catch (YoutubeExplode.Exceptions.VideoUnavailableException ex)
            {
                System.IO.File.WriteAllText(user.GetSetpath + name + "errorYotube.txt", ex.ToString());
                this.listBoxVideo.Items.Add(name + " - Video unavailable");
                this.loadingText.Visible = false;
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText(user.GetSetpath + name + "errorYotube.txt", ex.ToString());
                this.listBoxVideo.Items.Add(name + " Error");
                this.loadingText.Visible = false;

            }
            finally
            {

                if (IsOn >= ListNr)
                {
                    this.loadingText.Visible = false;
                    this.listBoxVideo.Items.Add("done");
                    MessageBox.Show("Alle er download");
                }
                else if (ListNr == 1)
                {
                    this.loadingText.Visible = false;
                }
                else
                {
                    IsOn++;
                }
            }
        }

        private void buttonPaht_Click(object sender, EventArgs e)
        {

            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.InitialDirectory = this.user.GetSetpath;
            dialog.IsFolderPicker = true;
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                user.GetSetpath = dialog.FileName;
                this.labelPAHT.Text = dialog.FileName;
            }

        }


        private string FileType
        {
            get
            {

                if (this.radioMp3.Checked)
                    return ".mp3";
                else
                    return ".mp4";
            }
        }



    }
}
