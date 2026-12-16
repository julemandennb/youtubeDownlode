
namespace YoutubeDownloader
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBoxUrl = new TextBox();
            Id = new Label();
            buttonVideo = new Button();
            buttonPlayList = new Button();
            radioMp3 = new RadioButton();
            radioMp4 = new RadioButton();
            buttonPaht = new Button();
            labelPAHT = new Label();
            listBoxVideo = new ListBox();
            labelVR = new Label();
            loadingText = new Label();
            radioButtonVideoId = new RadioButton();
            radioButtonVideoName = new RadioButton();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxUrl
            // 
            textBoxUrl.Location = new Point(41, 14);
            textBoxUrl.Margin = new Padding(4, 3, 4, 3);
            textBoxUrl.Name = "textBoxUrl";
            textBoxUrl.Size = new Size(568, 23);
            textBoxUrl.TabIndex = 0;
            // 
            // Id
            // 
            Id.AutoSize = true;
            Id.Location = new Point(13, 17);
            Id.Margin = new Padding(4, 0, 4, 0);
            Id.Name = "Id";
            Id.Size = new Size(18, 15);
            Id.TabIndex = 1;
            Id.Text = "ID";
            // 
            // buttonVideo
            // 
            buttonVideo.Location = new Point(41, 44);
            buttonVideo.Margin = new Padding(4, 3, 4, 3);
            buttonVideo.Name = "buttonVideo";
            buttonVideo.Size = new Size(88, 27);
            buttonVideo.TabIndex = 2;
            buttonVideo.Text = "Video";
            buttonVideo.UseVisualStyleBackColor = true;
            buttonVideo.Click += buttonVideo_Click;
            // 
            // buttonPlayList
            // 
            buttonPlayList.Location = new Point(135, 44);
            buttonPlayList.Margin = new Padding(4, 3, 4, 3);
            buttonPlayList.Name = "buttonPlayList";
            buttonPlayList.Size = new Size(88, 27);
            buttonPlayList.TabIndex = 3;
            buttonPlayList.Text = "PlayList";
            buttonPlayList.UseVisualStyleBackColor = true;
            buttonPlayList.Click += buttonPlayList_Click;
            // 
            // radioMp3
            // 
            radioMp3.AutoSize = true;
            radioMp3.Checked = true;
            radioMp3.Location = new Point(16, 25);
            radioMp3.Margin = new Padding(4, 3, 4, 3);
            radioMp3.Name = "radioMp3";
            radioMp3.Size = new Size(49, 19);
            radioMp3.TabIndex = 4;
            radioMp3.TabStop = true;
            radioMp3.Text = "MP3";
            radioMp3.UseVisualStyleBackColor = true;
            // 
            // radioMp4
            // 
            radioMp4.AutoSize = true;
            radioMp4.Location = new Point(16, 50);
            radioMp4.Margin = new Padding(4, 3, 4, 3);
            radioMp4.Name = "radioMp4";
            radioMp4.Size = new Size(49, 19);
            radioMp4.TabIndex = 5;
            radioMp4.Text = "MP4";
            radioMp4.UseVisualStyleBackColor = true;
            // 
            // buttonPaht
            // 
            buttonPaht.Location = new Point(14, 89);
            buttonPaht.Margin = new Padding(4, 3, 4, 3);
            buttonPaht.Name = "buttonPaht";
            buttonPaht.Size = new Size(88, 27);
            buttonPaht.TabIndex = 6;
            buttonPaht.Text = "Paht";
            buttonPaht.UseVisualStyleBackColor = true;
            buttonPaht.Click += buttonPaht_Click;
            // 
            // labelPAHT
            // 
            labelPAHT.AutoSize = true;
            labelPAHT.Location = new Point(108, 96);
            labelPAHT.Margin = new Padding(4, 0, 4, 0);
            labelPAHT.Name = "labelPAHT";
            labelPAHT.Size = new Size(0, 15);
            labelPAHT.TabIndex = 7;
            // 
            // listBoxVideo
            // 
            listBoxVideo.FormattingEnabled = true;
            listBoxVideo.Location = new Point(9, 130);
            listBoxVideo.Margin = new Padding(4, 3, 4, 3);
            listBoxVideo.Name = "listBoxVideo";
            listBoxVideo.Size = new Size(670, 184);
            listBoxVideo.TabIndex = 9;
            // 
            // labelVR
            // 
            labelVR.AutoSize = true;
            labelVR.Location = new Point(14, 318);
            labelVR.Margin = new Padding(4, 0, 4, 0);
            labelVR.Name = "labelVR";
            labelVR.Size = new Size(21, 15);
            labelVR.TabIndex = 10;
            labelVR.Text = "VR";
            // 
            // loadingText
            // 
            loadingText.AutoSize = true;
            loadingText.BackColor = SystemColors.Control;
            loadingText.Font = new Font("Microsoft Sans Serif", 68F, FontStyle.Regular, GraphicsUnit.Pixel, 0);
            loadingText.ForeColor = SystemColors.ActiveCaptionText;
            loadingText.Location = new Point(12, 40);
            loadingText.Margin = new Padding(4, 0, 4, 0);
            loadingText.Name = "loadingText";
            loadingText.Size = new Size(330, 78);
            loadingText.TabIndex = 999;
            loadingText.Text = "loading ...";
            loadingText.Visible = false;
            // 
            // radioButtonVideoId
            // 
            radioButtonVideoId.AutoSize = true;
            radioButtonVideoId.Checked = true;
            radioButtonVideoId.Location = new Point(9, 25);
            radioButtonVideoId.Margin = new Padding(4, 3, 4, 3);
            radioButtonVideoId.Name = "radioButtonVideoId";
            radioButtonVideoId.Size = new Size(69, 19);
            radioButtonVideoId.TabIndex = 12;
            radioButtonVideoId.TabStop = true;
            radioButtonVideoId.Text = "Video ID";
            radioButtonVideoId.UseVisualStyleBackColor = true;
            // 
            // radioButtonVideoName
            // 
            radioButtonVideoName.AutoSize = true;
            radioButtonVideoName.Location = new Point(9, 50);
            radioButtonVideoName.Margin = new Padding(4, 3, 4, 3);
            radioButtonVideoName.Name = "radioButtonVideoName";
            radioButtonVideoName.Size = new Size(88, 19);
            radioButtonVideoName.TabIndex = 13;
            radioButtonVideoName.Text = "Video name";
            radioButtonVideoName.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 5);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 14;
            label1.Text = "file format";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 5);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 15;
            label2.Text = "file name";
            // 
            // panel1
            // 
            panel1.Controls.Add(radioButtonVideoId);
            panel1.Controls.Add(radioButtonVideoName);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(349, 41);
            panel1.Name = "panel1";
            panel1.Size = new Size(102, 83);
            panel1.TabIndex = 1000;
            // 
            // panel2
            // 
            panel2.Controls.Add(label1);
            panel2.Controls.Add(radioMp3);
            panel2.Controls.Add(radioMp4);
            panel2.Location = new Point(259, 41);
            panel2.Name = "panel2";
            panel2.Size = new Size(84, 83);
            panel2.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 339);
            Controls.Add(loadingText);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(labelVR);
            Controls.Add(listBoxVideo);
            Controls.Add(labelPAHT);
            Controls.Add(buttonPaht);
            Controls.Add(buttonPlayList);
            Controls.Add(buttonVideo);
            Controls.Add(Id);
            Controls.Add(textBoxUrl);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MaximumSize = new Size(703, 378);
            MinimumSize = new Size(703, 378);
            Name = "Form1";
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YoutubeDownloader";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }
        #endregion

        private System.Windows.Forms.TextBox textBoxUrl;
        private System.Windows.Forms.Label Id;
        private System.Windows.Forms.Button buttonVideo;
        private System.Windows.Forms.Button buttonPlayList;
        private System.Windows.Forms.RadioButton radioMp3;
        private System.Windows.Forms.RadioButton radioMp4;
        private System.Windows.Forms.Button buttonPaht;
        private System.Windows.Forms.Label labelPAHT;
        private System.Windows.Forms.ListBox listBoxVideo;
        private System.Windows.Forms.Label labelVR;
        private System.Windows.Forms.Label loadingText;
        private RadioButton radioButtonVideoId;
        private RadioButton radioButtonVideoName;
        private Label label1;
        private Label label2;
        private Panel panel1;
        private Panel panel2;
    }
}

