using System.Drawing.Imaging;
using ExConvenienceStoreBarcode;

internal static class Tests
{
    private const string Sample = "91000000123456789012345678901130123100012342";

    // 旧版で生成したサンプルの黒白の幅をモジュール単位で固定。
    // Start C、FNC1、数字22組、シンボルチェックキャラクタ70、Stop の順。
    private const string SampleWidths =
        "211232" + "411131" +
        "412121" + "212222" + "212222" + "212222" + "112232" + "131123" +
        "331121" + "241112" + "214121" + "112232" + "131123" + "331121" +
        "241112" + "214121" + "231212" + "212123" + "112232" + "212321" +
        "212222" + "222122" + "312131" + "112133" +
        "112412" + "2331112";

    private static readonly (int Dpi, int Unit, int Width, int Height, double WidthMm, double HeightMm)[] Cases =
    [
        ( 300, 2,  636, 130, 53.848, 11.007),
        ( 400, 3,  944, 174, 59.944, 11.049),
        ( 480, 3,  960, 208, 50.800, 11.007),
        ( 600, 4, 1272, 260, 53.848, 11.007),
        (1200, 8, 2544, 520, 53.848, 11.007)
    ];

    private static int Main()
    {
        try
        {
            TestInput();
            Console.WriteLine("PASS 入力検証・チェックデジット・解像度");
            foreach (var (dpi, unit, width, height, widthMm, heightMm) in Cases)
                TestImage(dpi, unit, width, height, widthMm, heightMm);
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex);
            return 1;
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Throws<T>(Action action) where T : ArgumentException
    {
        try { action(); }
        catch (T ex) when (ex.GetType() == typeof(T)) { return; }
        throw new InvalidOperationException($"{typeof(T).Name} が発生しませんでした。");
    }

    private static void TestInput()
    {
        Check(ConvenienceStoreBarcode.IsValid(Sample), "有効な44桁");
        Check(ConvenienceStoreBarcode.GetValidationError(Sample) is null, "正常時のエラー情報");
        Check(ConvenienceStoreBarcode.DefaultDpi == 600 && new ConvenienceStoreBarcode(Sample).Dpi == 600,
            "既定の解像度");
        Check(ConvenienceStoreBarcode.SupportedDpis.SequenceEqual(Cases.Select(c => c.Dpi)),
            "対応する解像度の一覧");
        foreach (int dpi in new[] { -1, 0, 299, 360, 601, 1201 })
            Throws<ArgumentOutOfRangeException>(() => new ConvenienceStoreBarcode(Sample, dpi));

        // 43桁目を変え、44桁目のすべての値（0～9）を検証。
        const string expectedDigits = "4185296307";
        for (int i = 0; i < expectedDigits.Length; i++)
        {
            string prefix = Sample[..^2] + i;
            Check(ConvenienceStoreBarcode.CalculateCheckDigit(prefix) == expectedDigits[i] - '0',
                $"43桁目が {i} のモジュラス10");
            Check(ConvenienceStoreBarcode.IsValid(prefix + expectedDigits[i]), "チェックデジットの検証");
        }

        Check(!ConvenienceStoreBarcode.IsValid(null), "null を受理しました。");
        Check(!string.IsNullOrWhiteSpace(ConvenienceStoreBarcode.GetValidationError(null)), "null のエラー情報");
        Throws<ArgumentNullException>(() => new ConvenienceStoreBarcode(null!));
        Throws<ArgumentNullException>(() => ConvenienceStoreBarcode.CalculateCheckDigit(null!));
        string body = Sample[..^1];
        string wrongAi = "92" + Sample[2..^1] + "1"; // モジュラス10だけは正しい。
        string[] invalid = ["", body, Sample + "0", Sample + "\n", body + "3", wrongAi,
            body + "２", body + " ", body + "A", body + "\n", "９" + Sample[1..]];
        foreach (string digits in invalid)
        {
            Check(!ConvenienceStoreBarcode.IsValid(digits), "不正な入力を受理しました。");
            Check(!string.IsNullOrWhiteSpace(ConvenienceStoreBarcode.GetValidationError(digits)),
                "入力エラーの理由が空です。");
            Throws<ArgumentException>(() => new ConvenienceStoreBarcode(digits));
        }
        foreach (string digits in new[] { "", body[..^1], Sample, wrongAi[..^1], body[..^1] + "４" })
            Throws<ArgumentException>(() => ConvenienceStoreBarcode.CalculateCheckDigit(digits));

        // 画像用のモジュラス103は、入力のモジュラス10とは別に検証。
        Check(new ConvenienceStoreBarcode(Sample).SymbolCheckCharacter == 70, "サンプルのシンボルチェック");
        Check(new ConvenienceStoreBarcode(Sample[..^4] + "2762").SymbolCheckCharacter == 0, "シンボル値の下限");
        Check(new ConvenienceStoreBarcode(Sample[..^4] + "0799").SymbolCheckCharacter == 102, "シンボル値の上限");
    }

    private static void TestImage(int dpi, int unit, int width, int height, double widthMm, double heightMm)
    {
        var barcode = new ConvenienceStoreBarcode(Sample, dpi);
        Check(barcode.Dpi == dpi && barcode.DotsPerModule == unit, "解像度とモジュール幅");
        Check(barcode.QuietZonePixels == dpi / 10, "片側の余白");
        Check(barcode.WidthPixels == width && barcode.HeightPixels == height, "画像の画素数");
        Check(Math.Round(barcode.WidthMillimeters, 3) == widthMm &&
              Math.Round(barcode.HeightMillimeters, 3) == heightMm, "印刷寸法");

        using (Bitmap bitmap = barcode.CreateBitmap())
            CheckBitmap(bitmap, dpi, unit, width, height);

        byte[] png = barcode.CreatePng();
        using var stream = new MemoryStream(png);
        using var image = new Bitmap(stream);
        Check(image.RawFormat.Guid == ImageFormat.Png.Guid, "PNG形式");
        CheckBitmap(image, dpi, unit, width, height);
        string name = $"Sample_{dpi}dpi.png";
        File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory, name), png);
        Console.WriteLine($"PASS {dpi,4} dpi  {width} × {height} px  {widthMm:F3} × {heightMm:F3} mm  {name}");
    }

    private static void CheckBitmap(Bitmap image, int dpi, int unit, int width, int height)
    {
        Check(image.PixelFormat == PixelFormat.Format1bppIndexed, "白黒1ビット画像");
        Check(image.Width == width && image.Height == height, "出力の画素数");
        Check(Math.Abs(image.HorizontalResolution - dpi) < 0.1f &&
              Math.Abs(image.VerticalResolution - dpi) < 0.1f, "出力の解像度");

        int quiet = dpi / 10;
        int x = 0;
        CheckBand(quiet, Color.White);
        for (int i = 0; i < SampleWidths.Length; i++)
            CheckBand((SampleWidths[i] - '0') * unit, i % 2 == 0 ? Color.Black : Color.White);
        CheckBand(quiet, Color.White);
        Check(x == width, "余白を含む画像幅");

        void CheckBand(int pixels, Color color)
        {
            int expected = color.ToArgb();
            int end = x + pixels;
            for (; x < end; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (image.GetPixel(x, y).ToArgb() != expected)
                        throw new InvalidOperationException($"{dpi} dpi ({x}, {y}) の期待色は {color.Name} です。");
                }
            }
        }
    }
}
