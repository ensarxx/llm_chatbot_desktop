namespace LLMChatbot
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private RichTextBox rtbChat;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnSettings;
        private Button btnClear;
        private Panel panelTop;
        private Panel panelBottom;
        private Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rtbChat = new RichTextBox();
            this.txtMessage = new TextBox();
            this.btnSend = new Button();
            this.btnSettings = new Button();
            this.btnClear = new Button();
            this.panelTop = new Panel();
            this.panelBottom = new Panel();
            this.lblStatus = new Label();

            // panelTop
            this.panelTop.Dock = DockStyle.Top;
            this.panelTop.Height = 50;
            this.panelTop.BackColor = Color.FromArgb(45, 45, 48);
            this.panelTop.Padding = new Padding(10);

            // btnSettings
            this.btnSettings.Text = "⚙️ Ayarlar";
            this.btnSettings.FlatStyle = FlatStyle.Flat;
            this.btnSettings.ForeColor = Color.White;
            this.btnSettings.BackColor = Color.FromArgb(70, 70, 75);
            this.btnSettings.Size = new Size(100, 30);
            this.btnSettings.Location = new Point(10, 10);
            this.btnSettings.Click += new EventHandler(this.btnSettings_Click);
            this.panelTop.Controls.Add(this.btnSettings);

            // btnClear
            this.btnClear.Text = "🗑️ Temizle";
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.BackColor = Color.FromArgb(70, 70, 75);
            this.btnClear.Size = new Size(100, 30);
            this.btnClear.Location = new Point(120, 10);
            this.btnClear.Click += new EventHandler(this.btnClear_Click);
            this.panelTop.Controls.Add(this.btnClear);

            // lblStatus
            this.lblStatus.Text = "Hazır";
            this.lblStatus.ForeColor = Color.LightGreen;
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(240, 15);
            this.panelTop.Controls.Add(this.lblStatus);

            // rtbChat
            this.rtbChat.Dock = DockStyle.Fill;
            this.rtbChat.BackColor = Color.FromArgb(30, 30, 30);
            this.rtbChat.ForeColor = Color.White;
            this.rtbChat.Font = new Font("Segoe UI", 11F);
            this.rtbChat.ReadOnly = true;
            this.rtbChat.BorderStyle = BorderStyle.None;
            this.rtbChat.Padding = new Padding(10);

            // panelBottom
            this.panelBottom.Dock = DockStyle.Bottom;
            this.panelBottom.Height = 60;
            this.panelBottom.BackColor = Color.FromArgb(45, 45, 48);
            this.panelBottom.Padding = new Padding(10);

            // txtMessage
            this.txtMessage.Dock = DockStyle.Fill;
            this.txtMessage.BackColor = Color.FromArgb(60, 60, 65);
            this.txtMessage.ForeColor = Color.White;
            this.txtMessage.Font = new Font("Segoe UI", 11F);
            this.txtMessage.BorderStyle = BorderStyle.FixedSingle;
            this.txtMessage.Multiline = true;
            this.txtMessage.KeyDown += new KeyEventHandler(this.txtMessage_KeyDown);

            // btnSend
            this.btnSend.Text = "Gönder ➤";
            this.btnSend.Dock = DockStyle.Right;
            this.btnSend.Width = 100;
            this.btnSend.FlatStyle = FlatStyle.Flat;
            this.btnSend.BackColor = Color.FromArgb(0, 122, 204);
            this.btnSend.ForeColor = Color.White;
            this.btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnSend.Click += new EventHandler(this.btnSend_Click);

            this.panelBottom.Controls.Add(this.txtMessage);
            this.panelBottom.Controls.Add(this.btnSend);

            // Form1
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(800, 600);
            this.BackColor = Color.FromArgb(30, 30, 30);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Text = "LLM Chatbot";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MinimumSize = new Size(600, 400);
        }
    }
}
