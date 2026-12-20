namespace Krom_Windows_Course_VRS
{
    partial class MainPage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            SearchMusicGroupBox = new GroupBox();
            SearchTextBox = new TextBox();
            ListeVideo_dataGridView = new DataGridView();
            titleDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            authorDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            videoIdDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            videoInfosBindingSource = new BindingSource(components);
            Search_Btn = new Button();
            MusicPLayer_groupBox = new GroupBox();
            Player_dataGridView = new DataGridView();
            titleDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            authorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            videoIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            pastMusic = new Button();
            playBtn = new Button();
            nextMusic = new Button();
            PauseBtn = new Button();
            ComboBox_MenuSelector = new ComboBox();
            Idle_btn = new Button();
            Playlist_groupBox = new GroupBox();
            NewPlayList_Button = new Button();
            videoInfosBindingSource1 = new BindingSource(components);
            SearchMusicGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ListeVideo_dataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)videoInfosBindingSource).BeginInit();
            MusicPLayer_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Player_dataGridView).BeginInit();
            Playlist_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)videoInfosBindingSource1).BeginInit();
            SuspendLayout();
            // 
            // SearchMusicGroupBox
            // 
            SearchMusicGroupBox.Controls.Add(SearchTextBox);
            SearchMusicGroupBox.Controls.Add(ListeVideo_dataGridView);
            SearchMusicGroupBox.Controls.Add(Search_Btn);
            SearchMusicGroupBox.Enabled = false;
            SearchMusicGroupBox.Location = new Point(12, 41);
            SearchMusicGroupBox.Name = "SearchMusicGroupBox";
            SearchMusicGroupBox.Size = new Size(737, 224);
            SearchMusicGroupBox.TabIndex = 0;
            SearchMusicGroupBox.TabStop = false;
            SearchMusicGroupBox.Text = "Search Menu";
            // 
            // SearchTextBox
            // 
            SearchTextBox.Location = new Point(6, 31);
            SearchTextBox.Name = "SearchTextBox";
            SearchTextBox.Size = new Size(226, 23);
            SearchTextBox.TabIndex = 2;
            // 
            // ListeVideo_dataGridView
            // 
            ListeVideo_dataGridView.AllowUserToAddRows = false;
            ListeVideo_dataGridView.AllowUserToDeleteRows = false;
            ListeVideo_dataGridView.AllowUserToOrderColumns = true;
            ListeVideo_dataGridView.AutoGenerateColumns = false;
            ListeVideo_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ListeVideo_dataGridView.Columns.AddRange(new DataGridViewColumn[] { titleDataGridViewTextBoxColumn1, authorDataGridViewTextBoxColumn1, videoIdDataGridViewTextBoxColumn1 });
            ListeVideo_dataGridView.DataSource = videoInfosBindingSource;
            ListeVideo_dataGridView.Location = new Point(6, 61);
            ListeVideo_dataGridView.Name = "ListeVideo_dataGridView";
            ListeVideo_dataGridView.Size = new Size(713, 157);
            ListeVideo_dataGridView.TabIndex = 1;
            ListeVideo_dataGridView.CellContentDoubleClick += ListeVideo_dataGridView_CellContentDoubleClick;
            // 
            // titleDataGridViewTextBoxColumn1
            // 
            titleDataGridViewTextBoxColumn1.DataPropertyName = "Title";
            titleDataGridViewTextBoxColumn1.HeaderText = "Title";
            titleDataGridViewTextBoxColumn1.Name = "titleDataGridViewTextBoxColumn1";
            titleDataGridViewTextBoxColumn1.Width = 350;
            // 
            // authorDataGridViewTextBoxColumn1
            // 
            authorDataGridViewTextBoxColumn1.DataPropertyName = "Author";
            authorDataGridViewTextBoxColumn1.HeaderText = "Author";
            authorDataGridViewTextBoxColumn1.Name = "authorDataGridViewTextBoxColumn1";
            authorDataGridViewTextBoxColumn1.Width = 200;
            // 
            // videoIdDataGridViewTextBoxColumn1
            // 
            videoIdDataGridViewTextBoxColumn1.DataPropertyName = "VideoId";
            videoIdDataGridViewTextBoxColumn1.HeaderText = "VideoId";
            videoIdDataGridViewTextBoxColumn1.Name = "videoIdDataGridViewTextBoxColumn1";
            // 
            // videoInfosBindingSource
            // 
            videoInfosBindingSource.DataSource = typeof(VideoInfos);
            // 
            // Search_Btn
            // 
            Search_Btn.Location = new Point(244, 30);
            Search_Btn.Name = "Search_Btn";
            Search_Btn.Size = new Size(92, 24);
            Search_Btn.TabIndex = 1;
            Search_Btn.Text = "Recherche";
            Search_Btn.UseVisualStyleBackColor = true;
            Search_Btn.Click += Search_Btn_Click;
            // 
            // MusicPLayer_groupBox
            // 
            MusicPLayer_groupBox.Controls.Add(Player_dataGridView);
            MusicPLayer_groupBox.Controls.Add(pastMusic);
            MusicPLayer_groupBox.Controls.Add(playBtn);
            MusicPLayer_groupBox.Controls.Add(nextMusic);
            MusicPLayer_groupBox.Controls.Add(PauseBtn);
            MusicPLayer_groupBox.Enabled = false;
            MusicPLayer_groupBox.Location = new Point(18, 286);
            MusicPLayer_groupBox.Name = "MusicPLayer_groupBox";
            MusicPLayer_groupBox.Size = new Size(361, 224);
            MusicPLayer_groupBox.TabIndex = 2;
            MusicPLayer_groupBox.TabStop = false;
            MusicPLayer_groupBox.Text = "KRO-M Player";
            // 
            // Player_dataGridView
            // 
            Player_dataGridView.AllowUserToAddRows = false;
            Player_dataGridView.AllowUserToDeleteRows = false;
            Player_dataGridView.AllowUserToOrderColumns = true;
            Player_dataGridView.AutoGenerateColumns = false;
            Player_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Player_dataGridView.Columns.AddRange(new DataGridViewColumn[] { titleDataGridViewTextBoxColumn, authorDataGridViewTextBoxColumn, videoIdDataGridViewTextBoxColumn });
            Player_dataGridView.DataSource = videoInfosBindingSource;
            Player_dataGridView.Location = new Point(6, 51);
            Player_dataGridView.Name = "Player_dataGridView";
            Player_dataGridView.Size = new Size(346, 157);
            Player_dataGridView.TabIndex = 3;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            titleDataGridViewTextBoxColumn.HeaderText = "Title";
            titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            // 
            // authorDataGridViewTextBoxColumn
            // 
            authorDataGridViewTextBoxColumn.DataPropertyName = "Author";
            authorDataGridViewTextBoxColumn.HeaderText = "Author";
            authorDataGridViewTextBoxColumn.Name = "authorDataGridViewTextBoxColumn";
            // 
            // videoIdDataGridViewTextBoxColumn
            // 
            videoIdDataGridViewTextBoxColumn.DataPropertyName = "VideoId";
            videoIdDataGridViewTextBoxColumn.HeaderText = "VideoId";
            videoIdDataGridViewTextBoxColumn.Name = "videoIdDataGridViewTextBoxColumn";
            // 
            // pastMusic
            // 
            pastMusic.Location = new Point(6, 22);
            pastMusic.Name = "pastMusic";
            pastMusic.Size = new Size(75, 23);
            pastMusic.TabIndex = 6;
            pastMusic.Text = "⏮ ";
            pastMusic.UseVisualStyleBackColor = true;
            // 
            // playBtn
            // 
            playBtn.Location = new Point(87, 22);
            playBtn.Name = "playBtn";
            playBtn.Size = new Size(75, 23);
            playBtn.TabIndex = 3;
            playBtn.Text = "▶";
            playBtn.UseVisualStyleBackColor = true;
            // 
            // nextMusic
            // 
            nextMusic.Location = new Point(249, 22);
            nextMusic.Name = "nextMusic";
            nextMusic.Size = new Size(75, 23);
            nextMusic.TabIndex = 5;
            nextMusic.Text = " ⏭";
            nextMusic.UseVisualStyleBackColor = true;
            nextMusic.Click += nextMusic_Click;
            // 
            // PauseBtn
            // 
            PauseBtn.Location = new Point(168, 22);
            PauseBtn.Name = "PauseBtn";
            PauseBtn.Size = new Size(75, 23);
            PauseBtn.TabIndex = 4;
            PauseBtn.Text = "❚❚";
            PauseBtn.UseVisualStyleBackColor = true;
            // 
            // ComboBox_MenuSelector
            // 
            ComboBox_MenuSelector.FormattingEnabled = true;
            ComboBox_MenuSelector.Items.AddRange(new object[] { "Search", "Musics" });
            ComboBox_MenuSelector.Location = new Point(12, 12);
            ComboBox_MenuSelector.Name = "ComboBox_MenuSelector";
            ComboBox_MenuSelector.Size = new Size(121, 23);
            ComboBox_MenuSelector.TabIndex = 0;
            ComboBox_MenuSelector.SelectedIndexChanged += ComboBox_MenuSelector_SelectedIndexChanged;
            // 
            // Idle_btn
            // 
            Idle_btn.Location = new Point(139, 11);
            Idle_btn.Name = "Idle_btn";
            Idle_btn.Size = new Size(75, 23);
            Idle_btn.TabIndex = 3;
            Idle_btn.Text = "IDLE";
            Idle_btn.UseVisualStyleBackColor = true;
            Idle_btn.Click += Idle_btn_Click;
            // 
            // Playlist_groupBox
            // 
            Playlist_groupBox.Controls.Add(NewPlayList_Button);
            Playlist_groupBox.Location = new Point(385, 286);
            Playlist_groupBox.Name = "Playlist_groupBox";
            Playlist_groupBox.Size = new Size(303, 224);
            Playlist_groupBox.TabIndex = 4;
            Playlist_groupBox.TabStop = false;
            Playlist_groupBox.Text = "PlayList ";
            // 
            // NewPlayList_Button
            // 
            NewPlayList_Button.Location = new Point(222, 22);
            NewPlayList_Button.Name = "NewPlayList_Button";
            NewPlayList_Button.Size = new Size(75, 23);
            NewPlayList_Button.TabIndex = 0;
            NewPlayList_Button.Text = "Nouveau";
            NewPlayList_Button.UseVisualStyleBackColor = true;
            // 
            // videoInfosBindingSource1
            // 
            videoInfosBindingSource1.DataSource = typeof(VideoInfos);
            // 
            // MainPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 643);
            Controls.Add(Playlist_groupBox);
            Controls.Add(Idle_btn);
            Controls.Add(MusicPLayer_groupBox);
            Controls.Add(ComboBox_MenuSelector);
            Controls.Add(SearchMusicGroupBox);
            Name = "MainPage";
            Text = "KRO-M Windows";
            SearchMusicGroupBox.ResumeLayout(false);
            SearchMusicGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ListeVideo_dataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)videoInfosBindingSource).EndInit();
            MusicPLayer_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)Player_dataGridView).EndInit();
            Playlist_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)videoInfosBindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox SearchMusicGroupBox;
        private ComboBox ComboBox_MenuSelector;
        private DataGridView ListeVideo_dataGridView;
        private TextBox SearchTextBox;
        private Button Search_Btn;
        private Button nextMusic;
        private Button PauseBtn;
        private Button playBtn;
        private Button pastMusic;
        private GroupBox MusicPLayer_groupBox;
        private DataGridView Player_dataGridView;
        private Button Idle_btn;
        private DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn authorDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn videoIdDataGridViewTextBoxColumn;
        private BindingSource videoInfosBindingSource;
        private DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn authorDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn videoIdDataGridViewTextBoxColumn1;
        private GroupBox Playlist_groupBox;
        private Button NewPlayList_Button;
        private BindingSource videoInfosBindingSource1;
    }
}
