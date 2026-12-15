using System.Runtime.InteropServices;
using ExConvenienceStoreBarcode;

namespace BarcodeTester;

public partial class MainForm : Form
{
    private const string Sample = "91000000123456789012345678901130123100012342";
    private const string OutputInfo = "保存する PNG に目視文字は含まれません。";
    private static readonly Color Accent = Color.FromArgb(32, 84, 198);
    private static readonly Color Muted = Color.FromArgb(82, 100, 126);
    private static readonly Color ErrorColor = Color.FromArgb(184, 48, 41);
    private static readonly Color SuccessColor = Color.FromArgb(0, 120, 89);
    private static readonly (string Name, int Start, int Length)[] Fields =
    [
        ("識別子", 0, 2), ("請求書発行企業コード", 2, 6),
        ("自由使用欄", 8, 21), ("再発行区分", 29, 1),
        ("支払期限日", 30, 6), ("印紙フラグ", 36, 1),
        ("支払金額（円）", 37, 6), ("チェックデジット", 43, 1)
    ];

    private readonly List<Label> fieldValues = [];
    private ConvenienceStoreBarcode? barcode;
    private int dpi = ConvenienceStoreBarcode.DefaultDpi;

    public MainForm()
    {
        InitializeComponent();
        CreateFieldLabels();
        BindResolution(dpi300, 300);
        BindResolution(dpi400, 400);
        BindResolution(dpi480, 480);
        BindResolution(dpi600, 600);
        BindResolution(dpi1200, 1200);
        previewTab.CheckedChanged += ViewChanged;
        detailsTab.CheckedChanged += ViewChanged;
        previewTab.Checked = true;
        digitsBox.TextChanged += (_, _) => RefreshBarcode();
        digitsBox.Text = Sample;
    }

    private void CreateFieldLabels()
    {
        for (int i = 0; i < Fields.Length; i++)
        {
            var (name, start, length) = Fields[i];
            int col = i / 4 * 3;
            int row = i % 4;
            string range = length == 1 ? $"{start + 1}" : $"{start + 1}–{start + length}";
            AddCell(range, col, row, Muted, Font);
            AddCell(name, col + 1, row, Muted, Font);
            Label value = AddCell("", col + 2, row, ForeColor, preview.Font);
            value.AccessibleName = name;
            fieldValues.Add(value);
        }

        Label AddCell(string text, int col, int row, Color color, Font font)
        {
            var cell = new Label
            {
                Text = text, Dock = DockStyle.Fill, ForeColor = color, Font = font,
                Margin = Padding.Empty, TextAlign = ContentAlignment.MiddleLeft,
                BackColor = row % 2 == 0 ? Color.FromArgb(244, 247, 252) : Color.White
            };
            fieldsTable.Controls.Add(cell, col, row);
            return cell;
        }
    }

    private static void StyleOption(RadioButton option)
    {
        option.BackColor = option.Checked ? Accent : Color.FromArgb(239, 243, 250);
        option.ForeColor = option.Checked ? Color.White : Muted;
        option.FlatAppearance.MouseOverBackColor = option.Checked ? Accent : Color.FromArgb(222, 232, 250);
    }

    private void BindResolution(RadioButton option, int value)
    {
        option.AccessibleName = $"{value} dpi";
        option.Checked = value == dpi;
        StyleOption(option);
        option.CheckedChanged += (_, _) =>
        {
            StyleOption(option);
            if (!option.Checked) return;
            dpi = value;
            RefreshBarcode();
        };
    }

    private void ViewChanged(object? sender, EventArgs e)
    {
        var tab = (RadioButton)sender!;
        tab.ForeColor = tab.Checked ? Accent : Muted;
        tab.BackColor = tab.Checked ? Color.FromArgb(232, 240, 255) : Color.White;
        UpdateView();
    }

    private void UpdateView()
    {
        preview.Visible = barcode is not null && previewTab.Checked;
        fieldsTable.Visible = barcode is not null && detailsTab.Checked;
        emptyLabel.Visible = barcode is null;
    }

    private void RefreshBarcode()
    {
        string digits = digitsBox.Text;
        countLabel.Text = $"{digits.Length} / 44 桁";
        feedbackLabel.Text = OutputInfo;
        clearButton.Enabled = digits.Length > 0;
        bool validPrefix = digits.Length is 43 or 44 &&
            digits.StartsWith("91", StringComparison.Ordinal) && digits.All(char.IsAsciiDigit);
        addButton.Visible = validPrefix && digits.Length == 43;

        string? error = ConvenienceStoreBarcode.GetValidationError(digits);
        barcode = error is null ? new ConvenienceStoreBarcode(digits, dpi) : null;
        saveButton.Enabled = copyButton.Enabled = barcode is not null;
        saveButton.BackColor = barcode is null ? Color.FromArgb(218, 226, 238) : Accent;
        UpdateView();

        if (barcode is null)
        {
            preview.SetPreview(null, 0, "");
            foreach (Label value in fieldValues) value.Text = "";
            pixelValue.Text = sizeValue.Text = moduleValue.Text = quietValue.Text = "—";
            checkLabel.Text = "";
            statusLabel.ForeColor = ErrorColor;
            statusLabel.Text = error;
            emptyLabel.Text = "有効な44桁を入力すると、ここに結果が表示されます。";
            if (validPrefix)
            {
                int check = ConvenienceStoreBarcode.CalculateCheckDigit(digits[..43]);
                if (digits.Length == 43)
                {
                    statusLabel.ForeColor = Accent;
                    statusLabel.Text = $"43桁を確認しました。末尾に追加する数字は {check} です。";
                    emptyLabel.Text = "「チェックデジットを追加」で44桁を完成できます。";
                }
                else
                {
                    statusLabel.Text = $"{error}  計算値は {check} です。";
                }
            }
            else if (digits.Length == 0)
            {
                statusLabel.ForeColor = Muted;
                statusLabel.Text = "先頭が 91 の半角数字を43桁または44桁で入力します。";
            }
            else if (!digits.All(char.IsAsciiDigit))
                statusLabel.Text = "半角数字のみ有効です。空白・改行・記号は使えません。";
            else if (!digits.StartsWith("91", StringComparison.Ordinal) && digits.Length >= 2)
                statusLabel.Text = "先頭2桁は 91 です。";
            return;
        }

        statusLabel.ForeColor = SuccessColor;
        statusLabel.Text = "✓  形式チェック OK";
        checkLabel.Text = $"チェックデジット   {digits[43]}      /      シンボルチェック   {barcode.SymbolCheckCharacter}";
        pixelValue.Text = $"{barcode.WidthPixels} × {barcode.HeightPixels} px";
        sizeValue.Text = $"{barcode.WidthMillimeters:F3} × {barcode.HeightMillimeters:F3} mm";
        moduleValue.Text = $"{barcode.DotsPerModule} ドット";
        quietValue.Text = $"{barcode.QuietZonePixels} px  /  2.54 mm";
        for (int i = 0; i < Fields.Length; i++)
            fieldValues[i].Text = digits.Substring(Fields[i].Start, Fields[i].Length);

        string caption = $"({digits[..2]}){digits[2..8]}-{digits[8..30]}\n{digits[30..36]}-{digits[36]}-{digits[37..43]}-{digits[43]}";
        preview.SetPreview(barcode.CreateBitmap(), barcode.DotsPerModule, caption);
    }

    private void ResetButton_Click(object? sender, EventArgs e)
    {
        previewTab.Checked = true;
        dpi600.Checked = true;
        digitsBox.Text = Sample;
        digitsBox.Focus();
        digitsBox.SelectAll();
        feedbackLabel.Text = OutputInfo;
    }

    private void ClearButton_Click(object? sender, EventArgs e)
    {
        digitsBox.Clear();
        digitsBox.Focus();
    }

    private void AddButton_Click(object? sender, EventArgs e)
    {
        digitsBox.AppendText(ConvenienceStoreBarcode.CalculateCheckDigit(digitsBox.Text).ToString());
        digitsBox.Focus();
    }

    private void CopyButton_Click(object? sender, EventArgs e)
    {
        if (barcode is null) return;
        try
        {
            Clipboard.SetText(digitsBox.Text);
            feedbackLabel.Text = "44桁をクリップボードにコピーしました。";
        }
        catch (ExternalException)
        {
            feedbackLabel.Text = "コピーできませんでした。クリップボードの使用状況を確認してください。";
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (barcode is null) return;
        using var dialog = new SaveFileDialog
        {
            Title = "バーコード画像の保存",
            Filter = "PNG 画像 (*.png)|*.png",
            DefaultExt = "png",
            FileName = $"GS1-128_{dpi}dpi.png",
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            File.WriteAllBytes(dialog.FileName, barcode.CreatePng());
            feedbackLabel.Text = $"保存しました　{Path.GetFileName(dialog.FileName)}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ExternalException)
        {
            MessageBox.Show(this, ex.Message, "PNG を保存できませんでした", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
