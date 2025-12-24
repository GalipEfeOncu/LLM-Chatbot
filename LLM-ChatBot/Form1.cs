using System.Configuration;
using System.Text;
using System.Text.RegularExpressions;

namespace LLM_ChatBot
{
    public partial class Form1 : Form
    {
        private readonly string? apiKey = ConfigurationManager.AppSettings["GeminiApiKey"];
        private const string ModelId = "gemini-2.5-flash-lite";
        private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";

        private static readonly HttpClient client = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            CheckApiKey();
        }

        private void CheckApiKey()
        {
            if (string.IsNullOrEmpty(apiKey))
            {
                AppendChat("SİSTEM UYARISI: App.config dosyasında 'GeminiApiKey' bulunamadı veya boş! Lütfen kontrol edin.");
                txtMessage.Enabled = false;
                btnSend.Enabled = false;
            }
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            // Enter'a basıldıysa VE Shift'e basılmıyorsa gönder
            if (e.KeyCode == Keys.Enter && !e.Modifiers.HasFlag(Keys.Shift))
            {
                e.SuppressKeyPress = true; // "Dıt" sesini ve alt satıra inmeyi engelle
                await SendMessage();
            }
        }

        private async void btnSend_Click(object sender, EventArgs e) => await SendMessage();

        private async Task SendMessage()
        {
            string userMsg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(userMsg)) return;

            // UI Güncelleme
            AppendChat("Sen: " + userMsg);
            txtMessage.Clear();

            // Spam yapılmasın diye girişleri kilitle
            ToggleInput(false);

            // API'ye sor
            await AskGemini(userMsg);

            // Girişleri aç ve odağı kutuya ver
            ToggleInput(true);
            txtMessage.Focus();
        }

        private async Task AskGemini(string prompt)
        {
            string url = $"{BaseUrl}{ModelId}:generateContent?key={apiKey}";

            try
            {
                // JSON formatını bozacak karakterleri temizle
                string safePrompt = prompt.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n");

                // Basit JSON gövdesi
                string jsonBody = $"{{\"contents\": [{{ \"parts\": [{{ \"text\": \"{safePrompt}\" }}] }}]}}";

                StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                // İsteği gönder
                HttpResponseMessage response = await client.PostAsync(url, content);
                string responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Regex ile cevabı cımbızla
                    var match = Regex.Match(responseString, "\"text\":\\s*\"(.*?)\"", RegexOptions.Singleline);

                    if (match.Success)
                    {
                        // Unicode karakterleri (\n, \" vs.) düzelt
                        string cleanResponse = Regex.Unescape(match.Groups[1].Value);
                        AppendChat("Gemini: " + cleanResponse);
                    }
                }
                else
                {
                    AppendChat($"Hata: API isteği başarısız oldu. Durum Kodu: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                AppendChat("Bağlantı Hatası: " + ex.Message);
            }
        }

        private void AppendChat(string text)
        {
            rtbChat.AppendText(text + "\n\n");
            rtbChat.SelectionStart = rtbChat.Text.Length;
            rtbChat.ScrollToCaret(); // En alta kaydır
        }

        private void ToggleInput(bool state)
        {
            txtMessage.Enabled = state;
            btnSend.Enabled = state;
        }
    }
}
