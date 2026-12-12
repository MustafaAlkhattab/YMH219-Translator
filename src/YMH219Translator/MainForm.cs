namespace YMH219Translator;

public sealed class MainForm : Form
{
    private const int MaximumTextLength = 500;
    private readonly TranslationService _translationService = new();
    private readonly TranslationHistoryStore _historyStore = new();
    private readonly CancellationTokenSource _formLifetime = new();
    private readonly List<TranslationEntry> _history = [];
    private readonly ComboBox _sourceLanguage = CreateLanguageCombo();
    private readonly ComboBox _targetLanguage = CreateLanguageCombo();
    private readonly TextBox _sourceText = new();
    private readonly TextBox _translatedText = new();
    private readonly Label _characterCount = new();
    private readonly Label _status = new();
    private readonly Button _translateButton = new();
    private readonly ListBox _historyList = new();

    private static readonly LanguageOption[] Languages =
    [
        new("Türkçe", "tr"),
        new("İngilizce", "en"),
        new("Almanca", "de"),
        new("Fransızca", "fr"),
        new("İspanyolca", "es"),
        new("Arapça", "ar"),
        new("İtalyanca", "it"),
        new("Rusça", "ru"),
        new("Felemenkçe", "nl"),
        new("Portekizce", "pt"),
        new("Japonca", "ja"),
        new("Korece", "ko"),
        new("Çince (Basitleştirilmiş)", "zh-CN")
    ];

    public MainForm()
    {
        Text = "YMH219 Translator | Çok Dilli Sözlük ve Çeviri";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 720);
        Size = new Size(1180, 850);
        BackColor = Color.FromArgb(242, 246, 251);
        Font = new Font("Segoe UI", 10F);

        BuildInterface();
        Shown += LoadHistoryAsync;
        FormClosing += (_, _) => _formLifetime.Cancel();
    }

    private void BuildInterface()
    {
        var page = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(26, 22, 26, 16),
            ColumnCount = 1,
            RowCount = 5,
            BackColor = BackColor
        };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 92));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 156));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        Controls.Add(page);

        page.Controls.Add(BuildHeader(), 0, 0);
        page.Controls.Add(BuildLanguageBar(), 0, 1);
        page.Controls.Add(BuildEditors(), 0, 2);
        page.Controls.Add(BuildHistoryPanel(), 0, 3);
        page.Controls.Add(BuildFooter(), 0, 4);
    }

    private Control BuildHeader()
    {
        var header = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
        var badge = new Label
        {
            Text = "YMH 219  ·  API PROJECT",
            ForeColor = Color.FromArgb(26, 101, 224),
            Font = new Font("Segoe UI Semibold", 9F),
            AutoSize = true,
            Location = new Point(2, 4)
        };
        var title = new Label
        {
            Text = "Çok Dilli Sözlük ve Çeviri",
            ForeColor = Color.FromArgb(26, 39, 58),
            Font = new Font("Segoe UI Semibold", 23F),
            AutoSize = true,
            Location = new Point(0, 24)
        };
        var subtitle = new Label
        {
            Text = "Metninizi seçtiğiniz dile hızlıca çevirin.",
            ForeColor = Color.FromArgb(101, 116, 136),
            AutoSize = true,
            Location = new Point(3, 65)
        };
        header.Controls.AddRange([badge, title, subtitle]);
        return header;
    }

    private Control BuildLanguageBar()
    {
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = Color.White,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 12)
        };
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));

        bar.Controls.Add(new Label
        {
            Text = "KAYNAK DİL",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(101, 116, 136),
            Font = new Font("Segoe UI Semibold", 8.5F)
        }, 0, 0);
        StyleCombo(_sourceLanguage);
        _sourceLanguage.SelectedIndex = 0;
        bar.Controls.Add(_sourceLanguage, 1, 0);

        var swap = CreateButton("⇄", Color.FromArgb(236, 243, 253), Color.FromArgb(37, 99, 235), 44);
        swap.Font = new Font("Segoe UI", 17F);
        swap.Click += (_, _) => SwapLanguages();
        bar.Controls.Add(swap, 2, 0);

        StyleCombo(_targetLanguage);
        _targetLanguage.SelectedIndex = 1;
        bar.Controls.Add(_targetLanguage, 3, 0);
        bar.Controls.Add(new Label
        {
            Text = "HEDEF DİL",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(101, 116, 136),
            Font = new Font("Segoe UI Semibold", 8.5F)
        }, 4, 0);
        return bar;
    }

    private Control BuildEditors()
    {
        var editors = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackColor,
            Margin = new Padding(0)
        };
        editors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        editors.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        editors.Controls.Add(BuildEditorCard(isOutput: false), 0, 0);
        editors.Controls.Add(BuildEditorCard(isOutput: true), 1, 0);
        return editors;
    }

    private Control BuildEditorCard(bool isOutput)
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(16),
            BackColor = Color.White,
            Margin = new Padding(isOutput ? 8 : 0, 0, isOutput ? 0 : 8, 12)
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));

        var titleRow = new Panel { Dock = DockStyle.Fill };
        titleRow.Controls.Add(new Label
        {
            Text = isOutput ? "ÇEVİRİ" : "METNİNİZ",
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI Semibold", 9F),
            AutoSize = true,
            Location = new Point(0, 6)
        });
        if (!isOutput)
        {
            _characterCount.Text = $"0 / {MaximumTextLength}";
            _characterCount.ForeColor = Color.FromArgb(137, 151, 169);
            _characterCount.AutoSize = false;
            _characterCount.Size = new Size(90, 22);
            _characterCount.TextAlign = ContentAlignment.MiddleRight;
            _characterCount.Location = new Point(titleRow.ClientSize.Width - _characterCount.Width - 4, 4);
            titleRow.Resize += (_, _) => _characterCount.Location = new Point(titleRow.ClientSize.Width - _characterCount.Width - 4, 4);
            titleRow.Controls.Add(_characterCount);
        }

        var editor = isOutput ? _translatedText : _sourceText;
        editor.Dock = DockStyle.Fill;
        editor.Multiline = true;
        editor.AcceptsReturn = true;
        editor.ScrollBars = ScrollBars.Vertical;
        editor.BorderStyle = BorderStyle.None;
        editor.Font = new Font("Segoe UI", 12F);
        editor.ForeColor = Color.FromArgb(30, 41, 59);
        editor.BackColor = Color.White;
        editor.WordWrap = true;
        if (isOutput)
        {
            editor.ReadOnly = true;
            editor.PlaceholderText = "Çeviri burada görünecek...";
        }
        else
        {
            editor.MaxLength = MaximumTextLength;
            editor.PlaceholderText = "Çevirmek istediğiniz metni buraya yazın...";
            editor.TextChanged += (_, _) =>
            {
                _characterCount.Text = $"{_sourceText.Text.Length} / {MaximumTextLength}";
                _characterCount.ForeColor = _sourceText.Text.Length >= MaximumTextLength
                    ? Color.FromArgb(220, 38, 38)
                    : Color.FromArgb(137, 151, 169);
            };
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0)
        };
        if (isOutput)
        {
            var copyButton = CreateButton("Kopyala", Color.FromArgb(236, 243, 253), Color.FromArgb(37, 99, 235), 108);
            copyButton.Click += CopyTranslation;
            buttons.Controls.Add(copyButton);
            var clearButton = CreateButton("Temizle", Color.FromArgb(245, 247, 250), Color.FromArgb(71, 85, 105), 96);
            clearButton.Click += (_, _) => _translatedText.Clear();
            buttons.Controls.Add(clearButton);
        }
        else
        {
            _translateButton.Text = "Çeviriyi Göster  →";
            _translateButton.Size = new Size(180, 40);
            _translateButton.FlatStyle = FlatStyle.Flat;
            _translateButton.FlatAppearance.BorderSize = 0;
            _translateButton.BackColor = Color.FromArgb(37, 99, 235);
            _translateButton.ForeColor = Color.White;
            _translateButton.Font = new Font("Segoe UI Semibold", 10F);
            _translateButton.Cursor = Cursors.Hand;
            _translateButton.Click += TranslateButtonClick;
            buttons.Controls.Add(_translateButton);

            var clearButton = CreateButton("Metni Temizle", Color.FromArgb(245, 247, 250), Color.FromArgb(71, 85, 105), 120);
            clearButton.Click += (_, _) =>
            {
                _sourceText.Clear();
                _status.Text = "";
            };
            buttons.Controls.Add(clearButton);
        }

        card.Controls.Add(titleRow, 0, 0);
        card.Controls.Add(editor, 0, 1);
        card.Controls.Add(buttons, 0, 2);
        return card;
    }

    private Control BuildHistoryPanel()
    {
        var card = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(16, 10, 16, 10),
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 6)
        };
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        card.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 138));
        card.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        card.Controls.Add(new Label
        {
            Text = "ÇEVİRİ GEÇMİŞİ",
            ForeColor = Color.FromArgb(51, 65, 85),
            Font = new Font("Segoe UI Semibold", 9F),
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        }, 0, 0);
        var clearHistory = CreateButton("Geçmişi Sil", Color.FromArgb(245, 247, 250), Color.FromArgb(71, 85, 105), 118);
        clearHistory.Click += ClearHistory;
        card.Controls.Add(clearHistory, 1, 0);

        _historyList.Dock = DockStyle.Fill;
        _historyList.BorderStyle = BorderStyle.None;
        _historyList.Font = new Font("Segoe UI", 9.5F);
        _historyList.ForeColor = Color.FromArgb(71, 85, 105);
        _historyList.IntegralHeight = false;
        _historyList.HorizontalScrollbar = true;
        _historyList.SelectedIndexChanged += (_, _) => ShowHistoryEntry();
        card.Controls.Add(_historyList, 0, 1);
        card.SetColumnSpan(_historyList, 2);
        return card;
    }

    private Control BuildFooter()
    {
        var footer = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = BackColor,
            Margin = new Padding(0)
        };
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        _status.Dock = DockStyle.Fill;
        _status.AutoSize = false;
        _status.ForeColor = Color.FromArgb(71, 85, 105);
        _status.TextAlign = ContentAlignment.MiddleLeft;
        _status.Padding = new Padding(2, 0, 0, 0);
        footer.Controls.Add(_status, 0, 0);

        footer.Controls.Add(new Label
        {
            Text = "MyMemory API · İnternet gerekir",
            Dock = DockStyle.Fill,
            AutoSize = false,
            ForeColor = Color.FromArgb(137, 151, 169),
            TextAlign = ContentAlignment.MiddleRight
        }, 1, 0);
        return footer;
    }

    private async void LoadHistoryAsync(object? sender, EventArgs e)
    {
        _history.AddRange(await _historyStore.LoadAsync(_formLifetime.Token));
        RefreshHistoryList();
    }

    private async void TranslateButtonClick(object? sender, EventArgs e)
    {
        var source = SelectedLanguage(_sourceLanguage);
        var target = SelectedLanguage(_targetLanguage);
        var text = _sourceText.Text.Trim();
        if (string.IsNullOrWhiteSpace(text))
        {
            SetStatus("Lütfen çevrilecek bir metin yazın.", isError: true);
            _sourceText.Focus();
            return;
        }

        if (source.Code == target.Code)
        {
            SetStatus("Kaynak ve hedef diller farklı olmalıdır.", isError: true);
            return;
        }

        _translateButton.Enabled = false;
        _translateButton.Text = "Çeviriliyor...";
        SetStatus("Çeviri servisine bağlanılıyor...", isError: false);
        try
        {
            var result = await _translationService.TranslateAsync(text, source.Code, target.Code, _formLifetime.Token);
            _translatedText.Text = result;
            var entry = new TranslationEntry(text, result, source.Code, source.Name, target.Code, target.Name, DateTime.Now);
            _history.Insert(0, entry);
            if (_history.Count > 20)
            {
                _history.RemoveRange(20, _history.Count - 20);
            }

            RefreshHistoryList();
            try
            {
                await _historyStore.SaveAsync(_history, _formLifetime.Token);
                SetStatus("Çeviri tamamlandı ve geçmişe kaydedildi.", isError: false);
            }
            catch (IOException)
            {
                SetStatus("Çeviri tamamlandı; geçmiş dosyaya kaydedilemedi.", isError: true);
            }
            catch (UnauthorizedAccessException)
            {
                SetStatus("Çeviri tamamlandı; geçmiş klasörüne erişim izni yok.", isError: true);
            }
        }
        catch (OperationCanceledException) when (_formLifetime.IsCancellationRequested)
        {
            SetStatus("İşlem durduruldu.", isError: false);
        }
        catch (TaskCanceledException)
        {
            SetStatus("İstek zaman aşımına uğradı. İnternet bağlantısını kontrol edip yeniden deneyin.", isError: true);
        }
        catch (TranslationException ex)
        {
            SetStatus(ex.Message, isError: true);
        }
        catch (HttpRequestException)
        {
            SetStatus("Çeviri servisine ulaşılamadı. İnternet bağlantısını kontrol edin.", isError: true);
        }
        catch (Exception)
        {
            SetStatus("Beklenmeyen bir hata oluştu. Uygulamayı kapatmadan yeniden deneyebilirsiniz.", isError: true);
        }
        finally
        {
            if (!IsDisposed)
            {
                _translateButton.Enabled = true;
                _translateButton.Text = "Çeviriyi Göster  →";
            }
        }
    }

    private void CopyTranslation(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_translatedText.Text))
        {
            SetStatus("Kopyalanacak bir çeviri yok.", isError: true);
            return;
        }

        Clipboard.SetText(_translatedText.Text);
        SetStatus("Çeviri panoya kopyalandı.", isError: false);
    }

    private async void ClearHistory(object? sender, EventArgs e)
    {
        if (_history.Count == 0)
        {
            return;
        }

        var answer = MessageBox.Show(this, "Kayıtlı çeviri geçmişi silinsin mi?", "Geçmişi Sil", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        _history.Clear();
        RefreshHistoryList();
        _sourceText.Clear();
        _translatedText.Clear();
        try
        {
            await _historyStore.SaveAsync(_history, _formLifetime.Token);
            SetStatus("Çeviri geçmişi silindi.", isError: false);
        }
        catch (IOException)
        {
            SetStatus("Geçmiş ekrandan temizlendi; dosyaya kaydedilemedi.", isError: true);
        }
        catch (UnauthorizedAccessException)
        {
            SetStatus("Geçmiş ekrandan temizlendi; dosyaya erişim izni yok.", isError: true);
        }
    }

    private void ShowHistoryEntry()
    {
        if (_historyList.SelectedItem is not TranslationEntry entry)
        {
            return;
        }

        _sourceLanguage.SelectedItem = Languages.First(language => language.Code == entry.SourceLanguageCode);
        _targetLanguage.SelectedItem = Languages.First(language => language.Code == entry.TargetLanguageCode);
        _sourceText.Text = entry.SourceText;
        _translatedText.Text = entry.TranslatedText;
        SetStatus($"Geçmiş kaydı · {entry.CreatedAt:dd.MM.yyyy HH:mm}", isError: false);
    }

    private void RefreshHistoryList()
    {
        _historyList.BeginUpdate();
        _historyList.Items.Clear();
        foreach (var entry in _history)
        {
            _historyList.Items.Add(entry);
        }

        _historyList.EndUpdate();
    }

    private void SwapLanguages()
    {
        var source = SelectedLanguage(_sourceLanguage);
        var target = SelectedLanguage(_targetLanguage);
        _sourceLanguage.SelectedItem = target;
        _targetLanguage.SelectedItem = source;
        if (!string.IsNullOrWhiteSpace(_sourceText.Text) && !string.IsNullOrWhiteSpace(_translatedText.Text))
        {
            (_sourceText.Text, _translatedText.Text) = (_translatedText.Text, _sourceText.Text);
        }
    }

    private void SetStatus(string message, bool isError)
    {
        _status.Text = message;
        _status.ForeColor = isError ? Color.FromArgb(185, 28, 28) : Color.FromArgb(71, 85, 105);
    }

    private static ComboBox CreateLanguageCombo()
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 10F)
        };
        combo.Items.AddRange(Languages);
        return combo;
    }

    private static void StyleCombo(ComboBox combo)
    {
        combo.Dock = DockStyle.Fill;
        combo.FlatStyle = FlatStyle.Flat;
        combo.IntegralHeight = false;
        combo.DropDownHeight = 280;
        combo.Margin = new Padding(6, 4, 6, 4);
    }

    private static Button CreateButton(string text, Color background, Color foreground, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, 38),
            FlatStyle = FlatStyle.Flat,
            BackColor = background,
            ForeColor = foreground,
            Font = new Font("Segoe UI Semibold", 9F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 8, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    private static LanguageOption SelectedLanguage(ComboBox combo) => (LanguageOption)combo.SelectedItem!;

    private sealed record LanguageOption(string Name, string Code)
    {
        public override string ToString() => Name;
    }
}
