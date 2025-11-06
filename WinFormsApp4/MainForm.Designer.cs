namespace WinFormsApp4
{
    partial class MainForm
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
            pbImage = new PictureBox();
            btnLoadUrl = new Button();
            textBoxCount = new TextBox();
            fileSystemWatcher1 = new FileSystemWatcher();
            ((System.ComponentModel.ISupportInitialize)pbImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // pbImage
            // 
            pbImage.Location = new Point(12, 41);
            pbImage.Name = "pbImage";
            pbImage.Size = new Size(363, 397);
            pbImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbImage.TabIndex = 0;
            pbImage.TabStop = false;
            // 
            // btnLoadUrl
            // 
            btnLoadUrl.Location = new Point(381, 41);
            btnLoadUrl.Name = "btnLoadUrl";
            btnLoadUrl.Size = new Size(190, 403);
            btnLoadUrl.TabIndex = 1;
            btnLoadUrl.Text = "Завантажити";
            btnLoadUrl.UseVisualStyleBackColor = true;
            btnLoadUrl.Click += btnLoadUrl_Click;
            // 
            // textBoxCount
            // 
            textBoxCount.Location = new Point(12, 12);
            textBoxCount.Name = "textBoxCount";
            textBoxCount.Size = new Size(363, 23);
            textBoxCount.TabIndex = 2;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(583, 450);
            Controls.Add(textBoxCount);
            Controls.Add(btnLoadUrl);
            Controls.Add(pbImage);
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)pbImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbImage;
        private Button btnLoadUrl;
        private TextBox textBoxCount;
        private FileSystemWatcher fileSystemWatcher1;
    }
}
