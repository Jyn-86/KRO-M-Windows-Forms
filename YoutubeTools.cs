using System;
using System.Collections.Generic;
using System.Text;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Videos;
using YoutubeExplode.Videos.Streams;


namespace Krom_Windows_Course_VRS
{
    public class VideoInfos
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string VideoId { get; set; }
        public string Link { get; set; }
    }
    public class YoutubeTools
    {
        public YoutubeClient youtubeClient = new YoutubeClient();

        public async Task <List<VideoInfos>> SearchVideoAsync(string query) 
        {
            var VideoList = new List<VideoInfos>();
            try
            {

                var videos = await this.youtubeClient.Search.GetVideosAsync(query).CollectAsync(10);
                foreach (var result in videos)
                {
                    VideoList.Add(new VideoInfos
                    {
                        VideoId = result.Id,
                        Title = result.Title,
                        Author = result.Author.ChannelTitle,
                        Link = result.Url
                    });
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Une erreur est survenue :< ", ex);
            }
            return VideoList;
        }

        public async Task DownloadAudioAsync(string url, string filePath) // Mis en Task car le téléchargement est une opération asynchrone
        {
            try
            {
                // Get the title of the Video 
                var videoTitle = await youtubeClient.Videos.GetAsync(url);
                
                //if (filePath == string.Empty || filePath.Length < 0) 
                //{ 
                //    string audioTile = string.Concat(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), $"{videoTitle}.mp3"); 
                //}

                // Get the information of the video
                var streamManifest = await this.youtubeClient.Videos.Streams.GetManifestAsync(url);

                // Get the higher bitrate audio stream for a better quality
                var audioStreamInfo = streamManifest.GetAudioOnlyStreams().GetWithHighestBitrate();
                if (audioStreamInfo == null)
                    throw new InvalidOperationException("Aucun flux audio disponible pour cette vidéo.");
                
                // Download the video stream to the specified file path
                await this.youtubeClient.Videos.Streams.DownloadAsync(audioStreamInfo, filePath);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error downloading audio: {ex.Message}");
            }
        }
    }
}
