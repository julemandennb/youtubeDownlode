using System.Web;
using System.Xml.Linq;
using YoutubeExplode;
using YoutubeExplode.Converter;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Downloaders
{
    public class Youtube
    {
        private YoutubeClient _YoutubeClient;

        private string _OutputFilePath;

        public event Action<string, string,string> DownloadStatusChanged;

        public event Action<string, string, string> DownloadError;

        public event Action<int> UpdateHowMany;


        public Youtube(string outputFilePath)
        {
            var handler = new HttpClientHandler();
            var httpClient = new HttpClient(handler, true);
            handler.UseCookies = false;

            _YoutubeClient = new YoutubeClient(httpClient);
            _OutputFilePath = outputFilePath;
        }

        public async Task OneItme(string url, bool Ismp4, bool getName = false)
        {
            string fileName =  await GetVideoTitle(url, Ismp4, getName);

            await Download(url, fileName);
        }

        public async Task PlayList(string url, bool Ismp4, bool getName = false)
        {
            int ListNr = 0;

            await foreach (var batch in _YoutubeClient.Playlists.GetVideoBatchesAsync(url))
            {
                ListNr += batch.Items.Count;

                foreach (var video in batch.Items)
                {

                    string name = "";

                    if (getName)
                    {
                        name = video.Title;
                    }
                    else
                    {
                        name = video.Id.Value;
                    }

                    name = SanitizeFileName(name);

                    name += Ismp4 ? ".mp4" : ".mp3";

                    _ = Download(video.Id.Value, name);

                }
            }

            UpdateHowMany?.Invoke(ListNr);
        }

        private void UpdateStatus(string fileName,string Message, string status)
        {
            DownloadStatusChanged?.Invoke(fileName, Message, status);
        }

        private void ErrorStatus(string fileName, string ErrorType, string Message)
        {
            DownloadError?.Invoke(fileName, ErrorType, Message);
        }

        private async Task<string> GetVideoTitle(string videoUrl, bool Ismp4, bool getName = false)
        {
            string name = "";

            if (getName)
            {
                var video = await _YoutubeClient.Videos.GetAsync(videoUrl);
                name = video.Title;
                
            }
            else
            {
                if (Uri.TryCreate(videoUrl, UriKind.Absolute, out Uri res))
                    name = HttpUtility.ParseQueryString(res.Query).Get("v") ?? "";
                else
                    name = videoUrl;
            }
            name = SanitizeFileName(name);
            name += Ismp4 ? ".mp4" : ".mp3";
            return name;
        }

        private string SanitizeFileName(string fileName)
        {
            fileName = fileName.Replace(" ", "_").Replace(":", "").Replace("|", "").Replace("*", "").Replace("/", "").Replace(@"\", "").Replace("\"", "").Replace("'", "");
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c.ToString(), "");
            }
            return fileName;
        }

        private async Task Download(string videoUrl,string fileName)
        {
            try
            {
                string outputFilePath = Path.Combine(_OutputFilePath, fileName);
                await _YoutubeClient.Videos.DownloadAsync(videoUrl, outputFilePath);

                UpdateStatus(fileName, "Completed!", "Success");
            }
            catch (YoutubeExplode.Exceptions.VideoUnavailableException ex)
            {
                ErrorStatus(fileName, "VideoUnavailableException", ex.Message);
                UpdateStatus(fileName, "Error on YoutubeExplode", "Failed");
            }
            catch (Exception ex)
            {
               
                ErrorStatus(fileName, "Exception", ex.Message);
                UpdateStatus(fileName, "Error!", "Failed");

            }
        }

    }
}
