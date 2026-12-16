using Downloaders;
using GithubCheck;
using GithubCheck.Model;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.Diagnostics;
using System.Reflection;
using System.Security.Policy;
using YoutubeDownloader.Model;


namespace YoutubeDownloader
{
    public partial class Form1 : Form
    {
        private User _User;
        private int ListNr = 0;
        private int IsOn = 0;
        private List<FileError> ErrorTexts = new List<FileError>();

        private CheckUpdate _CheckUpdate;

        public Form1()
        {
            InitializeComponent();

            _User = new User().GetUser();

            this.labelPAHT.Text = _User.GetSetpath;
            this.labelVR.Text = "VR:" + Assembly.GetExecutingAssembly().GetName().Version;

            _CheckUpdate = new CheckUpdate("youtubeDownlode", "julemandennb", "youtubeDownlode");

            this.lastReleases();

        }

        private async void lastReleases()
        {
            ReleaseObj releaseObj = await _CheckUpdate.LastReleases();

            int onlineVR = Convert.ToInt32(releaseObj.Name.Replace(".", "").Replace(",", ""));

            int localVR = Convert.ToInt32(Assembly.GetExecutingAssembly().GetName().Version.ToString().Replace(".", "").Replace(",", ""));

            if (onlineVR > localVR)
            {
                if (MessageBox.Show("Vil du hent den nu", "ny Updata", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = releaseObj.HtmlUrl,
                        UseShellExecute = true
                    });
                }

            }

        }

        private void NullStil()
        {
            this.listBoxVideo.Items.Clear();
            ListNr = 0;
            IsOn = 0;
        }

        private void DownloadStatusChanged(string fileName, string Message, string status)
        {
            listBoxVideo.Items.Add($"{fileName} - {Message} - {status}");

            IsOn++;
            if (IsOn >= ListNr)
            {
                this.loadingText.Visible = false;

                if (ErrorTexts.Count > 0)
                {
                    this.listBoxVideo.Items.Add("this is done, but with errors");

                    DialogResult result = MessageBox.Show(
                        "Download completed with errors. Do you want to save the error details to you "+ _User.GetSetpath + "?",
                        "Errors Occurred", MessageBoxButtons.YesNo, MessageBoxIcon.Warning
                    );

                    if(result == DialogResult.Yes)
                    {
                        string errorFilePath = Path.Combine(_User.GetSetpath, "DownloadErrors.txt");
                        using (StreamWriter writer = new StreamWriter(errorFilePath))
                        {
                            foreach (var error in ErrorTexts)
                            {
                                writer.WriteLine($"File: {error.FileName}, Error Type: {error.ErrorType}, Message: {error.ErrorText}");
                                writer.WriteLine("\n");
                            }
                        }
                        MessageBox.Show($"Error details saved to {errorFilePath}");
                    }
                }
                else                
                {
                    this.listBoxVideo.Items.Add("this is done");
                    MessageBox.Show("this is done");
                }
            }
        }

        private void DownloadError(string fileName, string ErrorType, string Message)
        {
            ErrorTexts.Add(new FileError(Message, ErrorType, fileName));
        }

        private void UpdateHowMany(int ListNr)
        {
            this.ListNr = ListNr;
        }

        private void buttonVideo_Click(object sender, EventArgs e)
        {
            this.NullStil();

            if (this.textBoxUrl.Text.Length > 0)
            {
                this.loadingText.Visible = true;
                ListNr = 1;

                Youtube youtube = GetYoutube();
                _ = youtube.OneItme(this.textBoxUrl.Text, this.radioMp4.Checked, this.radioButtonVideoName.Checked);
            }

        }

        private void buttonPlayList_Click(object sender, EventArgs e)
        {
            this.NullStil();

            if (this.textBoxUrl.Text.Length > 0)
            {
                this.loadingText.Visible = true;
                ListNr = 1;

                Youtube youtube = GetYoutube();
                _ = youtube.PlayList(this.textBoxUrl.Text, this.radioMp4.Checked, this.radioButtonVideoName.Checked);
            }
        }

        private void buttonPaht_Click(object sender, EventArgs e)
        {
            CommonOpenFileDialog dialog = new CommonOpenFileDialog();
            dialog.InitialDirectory = _User.GetSetpath;
            dialog.IsFolderPicker = true;
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                _User.GetSetpath = dialog.FileName;
                this.labelPAHT.Text = dialog.FileName;
            }
        }

        private Youtube GetYoutube()
        {
            Youtube youtube = new Youtube(_User.GetSetpath);
            youtube.DownloadStatusChanged += DownloadStatusChanged;
            youtube.DownloadError += DownloadError;
            youtube.UpdateHowMany += UpdateHowMany;
            return youtube;
        }



    }
}
