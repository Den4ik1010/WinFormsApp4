using System.Diagnostics;

namespace WinFormsApp4
{
    public partial class MainForm : Form
    {
        string imgUrl = "https://thispersondoesnotexist.com/";
        private readonly HttpClient client = new();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        public async Task LoadImage(string filePath)
        {
            byte[] imageBytes = await client.GetByteArrayAsync(imgUrl);
            await File.WriteAllBytesAsync(filePath, imageBytes);

            using var ms = new MemoryStream(imageBytes);
            pbImage.Image = Image.FromStream(ms); 
        }

        private async void btnLoadUrl_Click(object sender, EventArgs e)
        {
            int count = 1;
            if (!int.TryParse(textBoxCount.Text, out count) || count < 1)
                count = 1;

            string folderPath = Path.Combine(Application.StartupPath, "DownloadedImages");
            Directory.CreateDirectory(folderPath);

            Stopwatch stopWatch = new();
            stopWatch.Start();

            for (int i = 1; i <= count; i++)
            {
                string filePath = Path.Combine(folderPath, $"person_{i}.jpg");
                await LoadImage(filePath);
            }

            stopWatch.Stop();
            TimeSpan ts = stopWatch.Elapsed;

            string elapsedTime = string.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            MessageBox.Show($"Завантажено {count} фото\nЧас виконання: {elapsedTime}");
        }
    }
}
