using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace ExConvenienceStoreBarcode;

/// <summary>コンビニ収納用の44桁から、左右の余白を含む白黒のGS1-128画像を作成します。</summary>
public sealed class ConvenienceStoreBarcode
{
    /// <summary>省略時の解像度（dpi）。</summary>
    public const int DefaultDpi = 600;

    private const int BarHeightMillimeters = 11;
    private const int DigitCount = 44;
    private readonly string widths;

    // GS1 Japan「標準料金代理収納ガイドライン」技術編 表4。1200dpiでは8ドットを使用。
    private static readonly Dictionary<int, int> ModuleWidths = new()
    {
        [300] = 2, [400] = 3, [480] = 3, [600] = 4, [1200] = 8
    };

    /// <summary>指定できる解像度（dpi）の昇順リスト。</summary>
    public static IReadOnlyList<int> SupportedDpis { get; } = Array.AsReadOnly(ModuleWidths.Keys.Order().ToArray());

    /// <summary>600dpiのプリンター用に作成します。</summary>
    /// <param name="digits">先頭の91と末尾のチェックデジットを含む半角数字44桁。</param>
    public ConvenienceStoreBarcode(string digits) : this(digits, DefaultDpi) { }

    /// <summary>印刷解像度を指定して作成します。可読文字は画像に含みません。</summary>
    /// <param name="digits">先頭の91と末尾のチェックデジットを含む半角数字44桁。</param>
    /// <param name="dpi">プリンターの解像度。<see cref="SupportedDpis"/> のいずれか。</param>
    /// <exception cref="ArgumentNullException">入力がnullです。</exception>
    /// <exception cref="ArgumentException">44桁の形式またはチェックデジットが不正です。</exception>
    /// <exception cref="ArgumentOutOfRangeException">指定した解像度に対応していません。</exception>
    public ConvenienceStoreBarcode(string digits, int dpi)
    {
        ArgumentNullException.ThrowIfNull(digits);
        if (GetValidationError(digits) is string error)
            throw new ArgumentException(error, nameof(digits));

        if (!ModuleWidths.TryGetValue(dpi, out int dots))
            throw new ArgumentOutOfRangeException(nameof(dpi), dpi, $"解像度は {string.Join("、", SupportedDpis)} dpi から選んでください。");

        Dpi = dpi;
        DotsPerModule = dots;
        (widths, SymbolCheckCharacter) = Gs1Code128.Encode(digits);
    }

    /// <summary>画像の水平・垂直解像度（dpi）。</summary>
    public int Dpi { get; }

    /// <summary>最小のバーまたはスペースを構成するドット数。</summary>
    public int DotsPerModule { get; }

    /// <summary>シンボルチェックキャラクタ（モジュラス103、0～102）。入力末尾の1桁とは別です。</summary>
    public int SymbolCheckCharacter { get; }

    /// <summary>左右それぞれの余白幅（ピクセル）。2.54mmは1インチの1/10です。</summary>
    public int QuietZonePixels => Dpi / 10;

    /// <summary>左右の余白を含む画像幅（ピクセル）。</summary>
    public int WidthPixels => Gs1Code128.ModuleCount * DotsPerModule + 2 * QuietZonePixels;

    /// <summary>バーの高さ（ピクセル）。11mmを下回らないように切り上げます。</summary>
    public int HeightPixels => (int)Math.Ceiling(BarHeightMillimeters * Dpi / 25.4);

    /// <summary>帳票に配置するときの左右余白込みの実寸幅（mm）。</summary>
    public double WidthMillimeters => WidthPixels * 25.4 / Dpi;

    /// <summary>帳票に配置するときの実寸高さ（mm）。</summary>
    public double HeightMillimeters => HeightPixels * 25.4 / Dpi;

    /// <summary>半角数字44桁、先頭91、末尾のモジュラス10を確認します。nullの場合はfalseを返します。</summary>
    public static bool IsValid(string? digits) => GetValidationError(digits) is null;

    /// <summary>44桁の検査で最初に見つかったエラーの説明を返します。正常な場合はnullを返します。</summary>
    public static string? GetValidationError(string? digits)
    {
        if (CheckFormat(digits, DigitCount) is string error)
            return error;

        return digits![^1] - '0' == ComputeCheckDigit(digits.AsSpan(0, DigitCount - 1))
            ? null : "44桁目のチェックデジットが一致しません。";
    }

    /// <summary>先頭91を含む半角数字43桁から、44桁目のチェックデジット（0～9）を計算します。</summary>
    /// <exception cref="ArgumentNullException">入力がnullです。</exception>
    /// <exception cref="ArgumentException">43桁の形式が不正です。</exception>
    public static int CalculateCheckDigit(string first43Digits)
    {
        ArgumentNullException.ThrowIfNull(first43Digits);
        if (CheckFormat(first43Digits, DigitCount - 1) is string error)
            throw new ArgumentException(error, nameof(first43Digits));

        return ComputeCheckDigit(first43Digits);
    }

    private static string? CheckFormat(string? digits, int length)
    {
        if (digits?.Length != length) return $"半角数字{length}桁を入力してください。";
        if (digits.AsSpan().ContainsAnyExceptInRange('0', '9')) return "半角数字以外の文字が含まれています。";
        if (!digits.StartsWith("91", StringComparison.Ordinal)) return "先頭2桁は91で指定してください。";
        return null;
    }

    private static int ComputeCheckDigit(ReadOnlySpan<char> first43Digits)
    {
        int sum = 0;
        for (int index = 0; index < first43Digits.Length; index++)
            sum += (first43Digits[index] - '0') * (index % 2 == 0 ? 3 : 1);
        return (10 - sum % 10) % 10;
    }

    /// <summary>白黒1ビットの画像を作成します。使用後は呼び出し側でDisposeします。</summary>
    public Bitmap CreateBitmap()
    {
        // 1行だけ描いて全行に複製し、補間や線幅の丸めを避けます。
        byte[] line = CreateScanLine();
        var image = new Bitmap(WidthPixels, HeightPixels, PixelFormat.Format1bppIndexed);
        try
        {
            image.SetResolution(Dpi, Dpi);
            ColorPalette palette = image.Palette;
            palette.Entries[0] = Color.Black;
            palette.Entries[1] = Color.White;
            image.Palette = palette;

            var area = new Rectangle(0, 0, WidthPixels, HeightPixels);
            BitmapData data = image.LockBits(area, ImageLockMode.WriteOnly, image.PixelFormat);
            try
            {
                for (int y = 0; y < area.Height; y++)
                    Marshal.Copy(line, 0, data.Scan0 + y * data.Stride, line.Length);
            }
            finally
            {
                image.UnlockBits(data);
            }
            return image;
        }
        catch
        {
            image.Dispose();
            throw;
        }
    }

    private byte[] CreateScanLine()
    {
        byte[] line = new byte[(WidthPixels + 7) / 8];
        Array.Fill(line, byte.MaxValue);

        int x = QuietZonePixels;
        for (int i = 0; i < widths.Length; i++)
        {
            int end = x + (widths[i] - '0') * DotsPerModule;
            if (i % 2 == 0)
            {
                // 黒バーのビットだけを落とします。左端は各バイトの最上位ビットです。
                for (int p = x; p < end; p++)
                    line[p / 8] &= (byte)(0xff ^ (0x80 >> (p % 8)));
            }
            x = end;
        }
        return line;
    }

    /// <summary>印刷解像度を設定したPNG形式のバイト配列を返します。</summary>
    public byte[] CreatePng()
    {
        using Bitmap image = CreateBitmap();
        using var stream = new MemoryStream();
        image.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }
}
