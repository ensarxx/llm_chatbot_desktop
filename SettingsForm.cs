using LLMChatbot.Services;

namespace LLMChatbot
{
    public partial class SettingsForm : Form
    {
        private readonly LLMService _llmService;
        private TextBox txtApiKey;
        private TextBox txtApiUrl;
        private ComboBox cmbModel;
        private ComboBox cmbProvider;
        private Button btnSave;
        private Button btnCancel;
        private Label lblApiKey;
        private Label lblApiUrl;
        private Label lblModel;
        private Label lblProvider;

        public SettingsForm(LLMService llmService)
        {
            _llmService = llmService;
            InitializeSettingsComponent();
        }

        private void InitializeSettingsComponent()
        {
            this.Text = "Ayarlar";
            this.Size = new Size(450, 330);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            // Labels
            lblProvider = new Label
            {
                Text = "Sağlayıcı:",
                ForeColor = Color.White,
                Location = new Point(20, 25),
                AutoSize = true
            };

            lblApiKey = new Label
            {
                Text = "API Anahtarı:",
                ForeColor = Color.White,
                Location = new Point(20, 75),
                AutoSize = true
            };

            lblApiUrl = new Label
            {
                Text = "API URL:",
                ForeColor = Color.White,
                Location = new Point(20, 125),
                AutoSize = true
            };

            lblModel = new Label
            {
                Text = "Model:",
                ForeColor = Color.White,
                Location = new Point(20, 175),
                AutoSize = true
            };

            // ComboBox for provider
            cmbProvider = new ComboBox
            {
                Location = new Point(120, 22),
                Size = new Size(290, 25),
                BackColor = Color.FromArgb(60, 60, 65),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbProvider.Items.AddRange(new object[] { "OpenAI", "Google Gemini" });
            cmbProvider.SelectedIndex = _llmService.GetProvider() == LLMProvider.OpenAI ? 0 : 1;
            cmbProvider.SelectedIndexChanged += CmbProvider_SelectedIndexChanged;

            // TextBoxes
            txtApiKey = new TextBox
            {
                Location = new Point(120, 72),
                Size = new Size(290, 25),
                BackColor = Color.FromArgb(60, 60, 65),
                ForeColor = Color.White,
                UseSystemPasswordChar = true
            };

            txtApiUrl = new TextBox
            {
                Location = new Point(120, 122),
                Size = new Size(290, 25),
                BackColor = Color.FromArgb(60, 60, 65),
                ForeColor = Color.White,
                Text = "https://api.openai.com/v1/chat/completions"
            };

            // ComboBox for models
            cmbModel = new ComboBox
            {
                Location = new Point(120, 172),
                Size = new Size(290, 25),
                BackColor = Color.FromArgb(60, 60, 65),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDown
            };
            UpdateModelList();

            // Buttons
            btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(230, 230),
                Size = new Size(85, 35),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "İptal",
                Location = new Point(325, 230),
                Size = new Size(85, 35),
                BackColor = Color.FromArgb(70, 70, 75),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.Click += (s, e) => this.Close();

            // Add controls
            this.Controls.AddRange(new Control[] {
                lblProvider, lblApiKey, lblApiUrl, lblModel,
                cmbProvider, txtApiKey, txtApiUrl, cmbModel,
                btnSave, btnCancel
            });
        }

        private void CmbProvider_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateModelList();
            UpdateApiUrl();
        }

        private void UpdateModelList()
        {
            cmbModel.Items.Clear();
            if (cmbProvider.SelectedIndex == 0) // OpenAI
            {
                cmbModel.Items.AddRange(new object[] {
                    "gpt-3.5-turbo",
                    "gpt-4",
                    "gpt-4-turbo",
                    "gpt-4o",
                    "gpt-4o-mini"
                });
            }
            else // Gemini
            {
                cmbModel.Items.AddRange(new object[] {
                    "gemini-2.0-flash",
                    "gemini-2.0-flash-lite",
                    "gemini-2.5-flash",
                    "gemini-2.5-flash-lite"
                });
            }
            cmbModel.SelectedIndex = 0;
        }

        private void UpdateApiUrl()
        {
            if (cmbProvider.SelectedIndex == 0) // OpenAI
            {
                txtApiUrl.Text = "https://api.openai.com/v1/chat/completions";
                txtApiUrl.Enabled = true;
            }
            else // Gemini
            {
                txtApiUrl.Text = "Gemini API (otomatik)";
                txtApiUrl.Enabled = false;
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show("Lütfen API anahtarını girin.", "Uyarı", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var provider = cmbProvider.SelectedIndex == 0 ? LLMProvider.OpenAI : LLMProvider.Gemini;
            _llmService.SetProvider(provider);
            _llmService.SetApiKey(txtApiKey.Text.Trim());
            
            if (provider == LLMProvider.OpenAI)
            {
                _llmService.SetApiUrl(txtApiUrl.Text.Trim());
            }
            
            _llmService.SetModel(cmbModel.Text);

            MessageBox.Show("Ayarlar kaydedildi!", "Başarılı", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
