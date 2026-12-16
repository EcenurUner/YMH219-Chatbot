using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot;

public partial class Form1 : Form
{
    private readonly ChatServisi chatServisi;

    private ComboBox cmbModels = null!;
    private Button btnRefreshModels = null!;
    private Button btnSaveHistory = null!;
    private Button btnLoadHistory = null!;
    private Button btnClearChat = null!;

    private ComboBox cmbRolePresets = null!;
    private TextBox txtSystemPrompt = null!;
    private RichTextBox rtbChatHistory = null!;
    private TextBox txtMessageInput = null!;
    private Button btnSend = null!;
    private Label lblStatus = null!;

    public Form1()
    {
        InitializeComponent();
        chatServisi = new ChatServisi();
        BuildCustomUi();
        this.Shown += async (s, e) => await LoadModelsAsync();
    }

    private void BuildCustomUi()
    {
        this.Text = "YMH219 - LLM ile Sohbet Botu (Ollama)";
        this.Size = new Size(1060, 720);
        this.MinimumSize = new Size(880, 580);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        this.BackColor = Color.FromArgb(241, 245, 249);

        this.Controls.Clear();

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 52,
            BackColor = Color.FromArgb(15, 23, 42),
            Padding = new Padding(16, 10, 16, 10)
        };

        var lblHeader = new Label
        {
            Text = "🤖 YMH219 - Yerel LLM Sohbet Botu (Ollama API)",
            Font = new Font("Segoe UI", 13f, FontStyle.Bold),
            ForeColor = Color.White,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        headerPanel.Controls.Add(lblHeader);

        var toolbar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.FromArgb(30, 41, 59),
            Padding = new Padding(14, 10, 14, 10),
            WrapContents = true
        };

        var lblModel = new Label
        {
            Text = "Model:",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 9, 4, 4)
        };

        cmbModels = new ComboBox
        {
            Width = 175,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9.5f),
            Margin = new Padding(0, 6, 8, 4)
        };
        cmbModels.SelectedIndexChanged += (s, e) =>
        {
            if (cmbModels.SelectedItem != null)
                chatServisi.SelectedModel = cmbModels.SelectedItem.ToString() ?? "llama3.2:latest";
        };

        btnRefreshModels = CreateToolbarButton("🔄 Modelleri Yenile", Color.FromArgb(14, 165, 233));
        btnRefreshModels.Click += async (s, e) => await LoadModelsAsync();

        btnSaveHistory = CreateToolbarButton("💾 Geçmişi Kaydet", Color.FromArgb(16, 185, 129));
        btnSaveHistory.Click += BtnSaveHistory_Click;

        btnLoadHistory = CreateToolbarButton("📂 Geçmişi Yükle", Color.FromArgb(245, 158, 11));
        btnLoadHistory.Click += BtnLoadHistory_Click;

        btnClearChat = CreateToolbarButton("🧹 Sohbeti Temizle", Color.FromArgb(239, 68, 68));
        btnClearChat.Click += BtnClearChat_Click;

        toolbar.Controls.Add(lblModel);
        toolbar.Controls.Add(cmbModels);
        toolbar.Controls.Add(btnRefreshModels);
        toolbar.Controls.Add(btnSaveHistory);
        toolbar.Controls.Add(btnLoadHistory);
        toolbar.Controls.Add(btnClearChat);

        var systemRolePanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.White,
            Padding = new Padding(14, 8, 14, 8)
        };

        var roleHeaderRow = new Panel
        {
            Dock = DockStyle.Top,
            Height = 28
        };

        var lblSystemRole = new Label
        {
            Text = "Sistem Talimatı / Bot Rolü:",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 41, 59),
            Dock = DockStyle.Left,
            Width = 195,
            TextAlign = ContentAlignment.MiddleLeft
        };

        cmbRolePresets = new ComboBox
        {
            Dock = DockStyle.Left,
            Width = 240,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 9f)
        };
        cmbRolePresets.Items.AddRange(new object[]
        {
            "YMH219 Ders Asistanı",
            "İngilizce Konuşma Öğretmeni",
            "Kısa ve Net Teknik Uzman",
            "Genel Yardımcı Asistan"
        });
        cmbRolePresets.SelectedIndex = 0;
        cmbRolePresets.SelectedIndexChanged += CmbRolePresets_SelectedIndexChanged;

        roleHeaderRow.Controls.Add(cmbRolePresets);
        roleHeaderRow.Controls.Add(lblSystemRole);

        txtSystemPrompt = new TextBox
        {
            Dock = DockStyle.Bottom,
            Font = new Font("Segoe UI", 9.5f),
            Text = chatServisi.SystemPrompt
        };

        systemRolePanel.Controls.Add(txtSystemPrompt);
        systemRolePanel.Controls.Add(roleHeaderRow);

        var statusPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 34,
            BackColor = Color.FromArgb(226, 232, 240),
            Padding = new Padding(14, 6, 14, 6)
        };

        lblStatus = new Label
        {
            Text = "Durum: Ollama modelleri kontrol ediliyor...",
            ForeColor = Color.FromArgb(30, 41, 59),
            Font = new Font("Segoe UI", 9f, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        };
        statusPanel.Controls.Add(lblStatus);

        var inputPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 90,
            BackColor = Color.White,
            Padding = new Padding(14, 10, 14, 10)
        };

        btnSend = new Button
        {
            Text = "📤 Gönder",
            Dock = DockStyle.Right,
            Width = 145,
            BackColor = Color.FromArgb(37, 99, 235),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.Click += BtnSend_Click;

        var inputSpacer = new Panel
        {
            Dock = DockStyle.Right,
            Width = 10
        };

        txtMessageInput = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 11f),
            PlaceholderText = "Mesajınızı buraya yazın (Göndermek için Enter, alt satır için Shift+Enter)..."
        };
        txtMessageInput.KeyDown += TxtMessageInput_KeyDown;

        inputPanel.Controls.Add(txtMessageInput);
        inputPanel.Controls.Add(inputSpacer);
        inputPanel.Controls.Add(btnSend);

        var chatContainer = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 10, 14, 10)
        };

        rtbChatHistory = new RichTextBox
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Segoe UI", 10.5f),
            ScrollBars = RichTextBoxScrollBars.Vertical
        };
        chatContainer.Controls.Add(rtbChatHistory);

        this.Controls.Add(chatContainer);
        this.Controls.Add(inputPanel);
        this.Controls.Add(statusPanel);
        this.Controls.Add(systemRolePanel);
        this.Controls.Add(toolbar);
        this.Controls.Add(headerPanel);

        AppendSystemNotice("Sohbet botuna hoş geldiniz! Yukarıdan model ve bot rolünü seçip mesaj yazabilirsiniz.");
    }

    private Button CreateToolbarButton(string text, Color backColor)
    {
        var button = new Button
        {
            Text = text,
            BackColor = backColor,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            AutoSize = true,
            MinimumSize = new Size(125, 34),
            Padding = new Padding(10, 2, 10, 2),
            Margin = new Padding(0, 2, 8, 2),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private void CmbRolePresets_SelectedIndexChanged(object? sender, EventArgs e)
    {
        txtSystemPrompt.Text = cmbRolePresets.SelectedIndex switch
        {
            0 => "Sen YMH 219 Nesne Tabanlı Programlama dersi için yardımcı olan, açık, kibar ve Türkçe yanıt veren bir ders asistanısın.",
            1 => "You are a friendly English tutor. Reply concisely in clear English and gently correct any grammar mistakes.",
            2 => "Sen deneyimli bir C# ve yazılım mimarısın. Teknik soruları kısa, net ve örneklerle Türkçe olarak yanıtla.",
            _ => "Sen yardımcı, kibar ve bilgili bir yapay zekâ asistanısın. Sorulara Türkçe ve anlaşılır cevaplar ver."
        };
    }

    private async Task LoadModelsAsync()
    {
        lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
        lblStatus.Text = "Ollama servisinden kurulu modeller alınıyor (http://localhost:11434)...";

        try
        {
            List<string> installed = await chatServisi.GetInstalledModelsAsync();
            cmbModels.Items.Clear();

            if (installed.Count > 0)
            {
                foreach (string modelName in installed)
                {
                    cmbModels.Items.Add(modelName);
                }

                int preferredIndex = installed.FindIndex(m => m.StartsWith("llama3.2", StringComparison.OrdinalIgnoreCase));
                cmbModels.SelectedIndex = preferredIndex >= 0 ? preferredIndex : 0;

                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.Text = $"✅ Ollama bağlantısı kuruldu | {installed.Count} model hazır ({chatServisi.SelectedModel})";
            }
            else
            {
                LoadFallbackModelList();
                lblStatus.ForeColor = Color.FromArgb(217, 119, 6);
                lblStatus.Text = "⚠️ Ollama açık ancak kurulu model listesi boş döndü.";
            }
        }
        catch (Exception ex)
        {
            LoadFallbackModelList();
            lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
            lblStatus.Text = $"❌ {ex.Message}";
        }
    }

    private void LoadFallbackModelList()
    {
        cmbModels.Items.Clear();
        cmbModels.Items.AddRange(new object[] { "llama3.2:latest", "gemma2:2b", "phi3:latest", "llava:latest" });
        cmbModels.SelectedIndex = 0;
    }

    private void TxtMessageInput_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            BtnSend_Click(sender, EventArgs.Empty);
        }
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        string userText = txtMessageInput.Text.Trim();
        if (string.IsNullOrWhiteSpace(userText))
        {
            MessageBox.Show("Lütfen göndermek için bir mesaj yazınız.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtMessageInput.Focus();
            return;
        }

        chatServisi.SystemPrompt = txtSystemPrompt.Text;
        chatServisi.SelectedModel = cmbModels.SelectedItem?.ToString() ?? "llama3.2:latest";

        AppendFormattedMessage("Sen", userText, DateTime.Now, Color.FromArgb(37, 99, 235));
        txtMessageInput.Clear();

        btnSend.Enabled = false;
        btnSend.Text = "⏳ Düşünüyor...";
        lblStatus.ForeColor = Color.FromArgb(37, 99, 235);
        lblStatus.Text = $"⏳ Yerel LLM ({chatServisi.SelectedModel}) yanıt üretiyor (arayüz kilitlenmeden asenkron çalışıyor)...";

        try
        {
            ChatMessage reply = await chatServisi.SendMessageAsync(userText);
            AppendFormattedMessage($"Bot ({chatServisi.SelectedModel})", reply.Content, reply.Timestamp, Color.FromArgb(5, 150, 105));

            lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
            lblStatus.Text = $"✅ Yanıt alındı | Toplam Mesaj (Bağlam): {chatServisi.History.Count}";
        }
        catch (Exception ex)
        {
            txtMessageInput.Text = userText;
            AppendSystemNotice($"HATA: {ex.Message}", isError: true);
            lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
            lblStatus.Text = $"❌ {ex.Message}";
            MessageBox.Show(ex.Message, "Ollama Bağlantı / Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            btnSend.Enabled = true;
            btnSend.Text = "📤 Gönder";
            txtMessageInput.Focus();
        }
    }

    private void BtnSaveHistory_Click(object? sender, EventArgs e)
    {
        if (chatServisi.History.Count == 0)
        {
            MessageBox.Show("Kaydedilecek henüz bir sohbet geçmişi yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Title = "Sohbet Geçmişini JSON Olarak Kaydet",
            Filter = "JSON Dosyası (*.json)|*.json",
            FileName = $"sohbet_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                chatServisi.SaveHistoryToFile(sfd.FileName);
                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.Text = $"💾 Sohbet geçmişi kaydedildi: {Path.GetFileName(sfd.FileName)}";
                MessageBox.Show("Sohbet geçmişi başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnLoadHistory_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Kayıtlı Sohbet Geçmişini Yükle",
            Filter = "JSON Dosyası (*.json)|*.json"
        };

        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                List<ChatMessage> loaded = chatServisi.LoadHistoryFromFile(ofd.FileName);
                rtbChatHistory.Clear();
                AppendSystemNotice($"'{Path.GetFileName(ofd.FileName)}' dosyasından {loaded.Count} mesaj yüklendi.");

                foreach (var msg in loaded)
                {
                    bool isUser = msg.Role.Equals("user", StringComparison.OrdinalIgnoreCase);
                    string senderTitle = isUser ? "Sen" : $"Bot ({chatServisi.SelectedModel})";
                    Color titleColor = isUser ? Color.FromArgb(37, 99, 235) : Color.FromArgb(5, 150, 105);
                    AppendFormattedMessage(senderTitle, msg.Content, msg.Timestamp, titleColor);
                }

                lblStatus.ForeColor = Color.FromArgb(5, 150, 105);
                lblStatus.Text = $"📂 Geçmiş yüklendi ({loaded.Count} mesaj) - Bağlam korundu.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Geçmiş yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnClearChat_Click(object? sender, EventArgs e)
    {
        chatServisi.ClearHistory();
        rtbChatHistory.Clear();
        AppendSystemNotice("Sohbet geçmişi ve bağlam hafızası temizlendi.");
        lblStatus.ForeColor = Color.FromArgb(30, 41, 59);
        lblStatus.Text = "🧹 Sohbet geçmişi temizlendi.";
        txtMessageInput.Focus();
    }

    private void AppendFormattedMessage(string senderName, string content, DateTime time, Color senderColor)
    {
        rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
        rtbChatHistory.SelectionLength = 0;

        rtbChatHistory.SelectionColor = senderColor;
        rtbChatHistory.SelectionFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        rtbChatHistory.AppendText($"[{time:HH:mm:ss}] {senderName}:{Environment.NewLine}");

        rtbChatHistory.SelectionColor = Color.FromArgb(15, 23, 42);
        rtbChatHistory.SelectionFont = new Font("Segoe UI", 10.5f, FontStyle.Regular);
        rtbChatHistory.AppendText($"{content}{Environment.NewLine}{Environment.NewLine}");

        rtbChatHistory.ScrollToCaret();
    }

    private void AppendSystemNotice(string text, bool isError = false)
    {
        rtbChatHistory.SelectionStart = rtbChatHistory.TextLength;
        rtbChatHistory.SelectionLength = 0;

        rtbChatHistory.SelectionColor = isError ? Color.FromArgb(220, 38, 38) : Color.FromArgb(100, 116, 139);
        rtbChatHistory.SelectionFont = new Font("Segoe UI", 9.5f, FontStyle.Italic);
        rtbChatHistory.AppendText($"• {text}{Environment.NewLine}{Environment.NewLine}");

        rtbChatHistory.ScrollToCaret();
    }
}
