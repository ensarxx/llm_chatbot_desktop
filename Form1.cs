using LLMChatbot.Services;

namespace LLMChatbot
{
    public partial class Form1 : Form
    {
        private readonly LLMService _llmService;
        private bool _isProcessing = false;

        public Form1()
        {
            InitializeComponent();
            _llmService = new LLMService();
            ShowWelcomeMessage();
        }

        private void ShowWelcomeMessage()
        {
            AppendMessage("Sistem", "LLM Chatbot'a hoş geldiniz! 🤖\n\nBaşlamak için:\n1. Ayarlar butonuna tıklayın\n2. API anahtarınızı girin\n3. Mesajınızı yazıp Gönder'e tıklayın\n", Color.Cyan);
        }

        private void AppendMessage(string sender, string message, Color color)
        {
            if (rtbChat.InvokeRequired)
            {
                rtbChat.Invoke(() => AppendMessage(sender, message, color));
                return;
            }

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = color;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.AppendText($"[{sender}] ");
            
            rtbChat.SelectionColor = Color.White;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
            rtbChat.AppendText($"{message}\n\n");
            
            rtbChat.ScrollToCaret();
        }

        private async void btnSend_Click(object? sender, EventArgs e)
        {
            await SendMessage();
        }

        private async void txtMessage_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendMessage();
            }
        }

        private async Task SendMessage()
        {
            if (_isProcessing) return;
            
            string message = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(message)) return;

            _isProcessing = true;
            txtMessage.Clear();
            txtMessage.Enabled = false;
            btnSend.Enabled = false;
            lblStatus.Text = "Düşünüyor...";
            lblStatus.ForeColor = Color.Yellow;

            AppendMessage("Siz", message, Color.LightGreen);

            try
            {
                string response = await _llmService.SendMessageAsync(message);
                AppendMessage("AI", response, Color.LightBlue);
            }
            catch (Exception ex)
            {
                AppendMessage("Hata", ex.Message, Color.Red);
            }
            finally
            {
                _isProcessing = false;
                txtMessage.Enabled = true;
                btnSend.Enabled = true;
                lblStatus.Text = "Hazır";
                lblStatus.ForeColor = Color.LightGreen;
                txtMessage.Focus();
            }
        }

        private void btnSettings_Click(object? sender, EventArgs e)
        {
            using var settingsForm = new SettingsForm(_llmService);
            settingsForm.ShowDialog(this);
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Tüm sohbet geçmişi silinecek. Emin misiniz?", 
                "Sohbeti Temizle", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                rtbChat.Clear();
                _llmService.ClearHistory();
                ShowWelcomeMessage();
            }
        }
    }
}
