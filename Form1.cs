namespace Krom_Windows_Course_VRS
{
    public partial class MainPage : Form
    {
        // Playlist des Likes (playlist de base)
        private Playlist inter_playlist = null;
        // Nos outils utilisant YoutubeExplode
        private YoutubeTools Youtube_Tools = null;
        public MainPage()
        {
            InitializeComponent();
            // Instancier la class Playlist & YoutubeTools
            inter_playlist = new Playlist();
            Youtube_Tools = new YoutubeTools();
        }

        private void ComboBox_MenuSelector_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.SearchMusicGroupBox.Enabled = false;
            this.MusicPLayer_groupBox.Enabled = false;
            this.ListeVideo_dataGridView.DataSource = null;
            this.Player_dataGridView.DataSource = null;

            switch (this.ComboBox_MenuSelector.SelectedIndex)
            {
                case 0:
                    this.SearchMusicGroupBox.Enabled = true;
                    break;

                case 1:
                    this.MusicPLayer_groupBox.Enabled = true;
                    break;
            }
        }
        private async void Search_Btn_Click(object sender, EventArgs e)
        {
            // Liste qui contient la recherche 
            List<VideoInfos> TL_VideoInfos = null;

            // instancier la classe Downloader
            var Youtube_Tools = new YoutubeTools();

            try
            {
                if (this.SearchTextBox.Text != string.Empty)
                {
                    TL_VideoInfos = await Youtube_Tools.SearchVideoAsync(this.SearchTextBox.Text);

                    // Clear le dataGridView
                    this.ListeVideo_dataGridView.DataSource = null;

                    // Encoder les videos dans le DataGrid
                    this.ListeVideo_dataGridView.DataSource = TL_VideoInfos;
                }
                else throw new ArgumentNullException();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex}", "Error", MessageBoxButtons.OK);
            }
        }


        private void nextMusic_Click(object sender, EventArgs e)
        {

        }



        private void Idle_btn_Click(object sender, EventArgs e)
        {
            this.ComboBox_MenuSelector.SelectedIndex = -1;
        }

        private void pastMusic_Click(object sender, EventArgs e)
        {

        }

        private async void ListeVideo_dataGridView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignorer le clic sur l'en-tête de colonnes
            if (e.RowIndex < 0)
                return;

            if (this.ListeVideo_dataGridView.Rows[e.RowIndex].DataBoundItem is not VideoInfos selectedVideo)
                return;

            // Empêcher un double lancement pendant un téléchargement en cours
            this.ListeVideo_dataGridView.Enabled = false;
            try
            {
                // Utilise l'URL complète à partir du VideoId
                string url = $"{selectedVideo.Link}";

                // Nom de fichier propre (sans caractères interdits sous Windows)
                string safeTitle = string.Concat(
                    selectedVideo.Title.Split(Path.GetInvalidFileNameChars())
                );

                string outputPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                    $"{safeTitle}.mp3"
                );

                await Youtube_Tools.DownloadAudioAsync(url, outputPath);

                MessageBox.Show(
                    $"Téléchargement terminé :\n{selectedVideo.Title}\n\n{outputPath}",
                    "Succès",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur pendant le téléchargement : {ex.Message}",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                this.ListeVideo_dataGridView.Enabled = true;
            }
        }
    }
}
