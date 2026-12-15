# コンビニ収納用 GS1-128 バーコード

**日本語** · [English](#english)

`ExConvenienceStoreBarcode` は、コンビニ収納用の **半角数字44桁** を検査し、左右の余白を含む白黒1ビットの PNG または `Bitmap` を生成する Windows 用の C# ライブラリです。付属の WinForms アプリで、数字の内訳、チェックデジット、プリンターの解像度ごとの出力寸法を確認できます。

![WinForms のプレビュー。入力した44桁、チェック値、600 dpi のバーコードと出力寸法](docs/images/preview.png)

**まず試すには** [ソリューション](ExConvenienceStoreBarcode.slnx) を Visual Studio 2026 で開き、`BarcodeTester` を起動します。そのまま **「PNG を保存…」** を押すと [600 dpi の出力例](docs/images/sample-600dpi.png) と同じ画像を作れます。画面のバーの下にある2行は確認用です。保存画像にはバーと余白だけが入ります。

[セットアップ](#セットアップ) ・ [画面の使い方](#画面の使い方) ・ [44桁の仕様](#44桁の仕様) ・ [組み込み例](#組み込み例) ・ [公開API](#公開api) ・ [符号化の仕様](#符号化の仕様) ・ [印刷寸法](#印刷寸法) ・ [テスト](#テスト)

> すべての例とスクリーンショットは架空のテストデータです。「形式チェック OK」は、文字種、桁数、識別子と末尾の検査に通ったことを示します。実在する請求や、店舗での支払いに使えることを保証するものではありません。

## セットアップ

| 項目 | 内容 |
|---|---|
| 動作環境 | Windows、.NET 11 Desktop Runtime |
| 開発環境 | Visual Studio 2026 18.12 以降、ワークロード「.NET デスクトップ開発」、.NET 11 SDK |
| 確認した環境 | Windows x64、Visual Studio Community 2026 18.12.0 と 18.13.1（MSBuild）、.NET SDK 11.0.100 と 11.0.101 |
| ターゲット | `net11.0-windows`、Any CPU、Debug / Release |
| 依存関係 | .NET の Windows Forms と System.Drawing。追加の NuGet パッケージ、専用バーコードフォント、Excel、データベースは不要 |

必要なツールは Microsoft の [.NET の Windows へのインストール](https://learn.microsoft.com/ja-jp/dotnet/core/install/windows) と [SDK と Visual Studio の対応表](https://learn.microsoft.com/ja-jp/dotnet/core/porting/versioning-sdk-msbuild-vs) で確認できます。

### Visual Studio で起動する

1. ソース一式を取得して展開し、`ExConvenienceStoreBarcode.slnx` を開きます。
2. ソリューション エクスプローラーで `BarcodeTester` を右クリックし、「スタートアップ プロジェクトに設定」を選びます。
3. 構成を `Debug` または `Release`、プラットフォームを `Any CPU` にして、**Ctrl + Shift + B** でビルドします。
4. **F5** でデバッグ実行します。デバッグせず起動する場合は **Ctrl + F5** を使います。フォームの配置を編集するときは `BarcodeTester/MainForm.cs` を選んで **Shift + F7** を押します。

### PowerShell で起動する

リポジトリのルートで実行します。`dotnet build` は必要な復元も行います。

```powershell
dotnet --version
dotnet build .\ExConvenienceStoreBarcode.slnx -c Release
dotnet run --project .\BarcodeTester\BarcodeTester.csproj -c Release --no-build
```

| プロジェクト | 役割 | Release ビルド後の主なファイル |
|---|---|---|
| [BarcodeTester](BarcodeTester/BarcodeTester.csproj) | WinForms テストアプリ | `BarcodeTester/bin/Release/net11.0-windows/BarcodeTester.exe` |
| [ExConvenienceStoreBarcode](ExConvenienceStoreBarcode/ExConvenienceStoreBarcode.csproj) | 入力検査、符号化、画像生成 | `ExConvenienceStoreBarcode/bin/Release/net11.0-windows/ExConvenienceStoreBarcode.dll` |
| [Tests](Tests/Tests.csproj) | コンソール形式の自動テスト | `Tests/bin/Release/net11.0-windows/Tests.exe` |

ビルド済みのアプリを別の PC で試す場合は、対象 PC に .NET 11 Desktop Runtime を用意し、`BarcodeTester` の出力フォルダー内の DLL、`.deps.json`、`.runtimeconfig.json` も EXE と一緒に配置します。

## 画面の使い方

### 44桁を入力して保存する

起動時は次のサンプルと **600 dpi** が選択されています。自分のテストデータを試すには「バーコード番号」で **Ctrl + A** を押し、区切りのない44桁を貼り付けます。

```text
91000000123456789012345678901130123100012342
```

| 操作 | 確認できること |
|---|---|
| 番号を入力・変更 | 入力のたびに検査し、結果をすぐに表示します。サンプルでは末尾のチェックデジットは `2`、シンボルチェックは `70` です。 |
| 「解像度 (dpi)」 | `300`、`400`、`480`、`600`、`1200` を選べます。画像サイズ、印刷寸法、最小モジュール幅、片側の余白が連動します。 |
| 「プレビュー」 | 余白を含むバーコードと、帳票用の目視文字の配置例を表示します。画面の表示倍率は印刷倍率に影響しません。 |
| 「44桁の内訳」 | 左から数えた桁位置、項目名、先頭のゼロを含む元の値を表示します。内訳表示中も同じバーコードを保存できます。 |
| 「44桁をコピー」 | 検査に通った44桁を区切りなしで Windows のクリップボードにコピーします。 |
| 「PNG を保存…」 | 保存先を選びます。既定の名前は `GS1-128_600dpi.png` のように解像度を含みます。保存には選択した解像度の元画像を使います。 |
| 「クリア」 | 入力と前の結果を消します。解像度と選択中の表示は維持します。 |
| 「サンプルに戻す」 | 架空の44桁、600 dpi、プレビュー表示に戻します。 |

アプリ内に入力履歴を保存する機能や外部送信機能はありません。コピーした番号や保存した PNG はアプリを閉じた後も残る場合があります。実データの扱いには注意してください。

### 43桁からチェックデジットを追加する

上のサンプルの末尾 `2` を削除するか、次の43桁を入力します。

```text
9100000012345678901234567890113012310001234
```

先頭が `91` の半角数字43桁なら、計算値が表示されて **「チェックデジットを追加」** が現れます。押すと末尾に `2` が付き、画像を保存できるようになります。

![43桁入力時に、追加予定の数字2とチェックデジットを追加するボタンが表示される画面](docs/images/check-digit.png)

### エラーを確認する

サンプルの最後の `2` を `3` に変えると、計算上の値が `2` と表示されます。入力済みの44桁は自動補正しません。元の43桁にも誤りがないか、入力元と照合してから直します。

![末尾を3に変えた例。エラーと計算値が表示され、画像と寸法が消え、コピーと保存が無効になる](docs/images/error.png)

桁数の過不足、全角数字、空白、改行、ハイフン、先頭の識別子違いでも保存は無効になります。前の番号の画像、内訳、寸法は残りません。

## 44桁の仕様

[GS1 Japan・日本代理収納サービス協会「GS1-128シンボルによる標準料金代理収納ガイドライン」第6版](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html)（2024年3月、冊子16ページの表1）に沿った区切りです。桁位置は左端を1として数えます。

| 位置 | 桁数 | 項目 | サンプル値 | 取り扱い |
|---|---:|---|---|---|
| 1–2 | 2 | GS1 アプリケーション識別子 | `91` | このライブラリでは `91` 固定 |
| 3–8 | 6 | 請求書発行企業コード | `000000` | 7桁の GS1 事業者コードから先頭の `4` を除いた部分。例はダミー |
| 9–29 | 21 | 自由使用欄 | `123456789012345678901` | 収納明細番号など、契約ごとの割り当て |
| 30 | 1 | 再発行区分 | `1` | 再発行を識別する値 |
| 31–36 | 6 | 支払期限日 | `301231` | `YYMMDD`。期限を設けない場合の値は `999999` |
| 37 | 1 | 印紙フラグ | `0` | `0` は貼付なし、`1` は貼付あり、`2`～`9` は予約 |
| 38–43 | 6 | 支払金額 | `001234` | 円単位。例は 1,234 円 |
| 44 | 1 | 全体チェックデジット | `2` | 先頭43桁からモジュラス10で計算 |

![1200 dpi を選択した内訳画面。桁位置と8項目の値を左右4行ずつ表示](docs/images/details.png)

**ライブラリの検査範囲** は、44文字、ASCII の `0`～`9`、先頭 `91`、末尾のモジュラス10です。企業コードの実在、自由使用欄の意味、再発行の重複、期限の有効性、印紙の要否、金額の上限などは呼び出し側の業務ルールで検査します。

番号は最初から最後まで文字列で扱います。整数や浮動小数点数への変換、表計算ソフトでの数値扱いは桁や精度の損失につながります。括弧やハイフンは目視用の表示だけに使います。

## 組み込み例

### プロジェクト参照

呼び出し側も `net11.0-windows` を対象にして `UseWindowsForms` を有効にします。Visual Studio の「プロジェクト参照の追加」で `ExConvenienceStoreBarcode` を選びます。たとえば、ルート直下の `Example` フォルダーにコンソールアプリを作る場合は次の `Example.csproj` を使えます。

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../ExConvenienceStoreBarcode/ExConvenienceStoreBarcode.csproj" />
  </ItemGroup>
</Project>
```

### 画像を生成する

次の内容を `Example/Program.cs` に保存し、ルートで `dotnet run --project .\Example` を実行します。カレントディレクトリの `sample.png` と `sample.bmp` に書き込みます。同名ファイルがある場合は上書きに注意してください。

```csharp
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ExConvenienceStoreBarcode;

string digits = "91000000123456789012345678901130123100012342";
if (ConvenienceStoreBarcode.GetValidationError(digits) is string error)
{
    Console.Error.WriteLine(error);
    return;
}

var barcode = new ConvenienceStoreBarcode(digits, 600);
byte[] png = barcode.CreatePng();
File.WriteAllBytes("sample.png", png);

Console.WriteLine($"{barcode.WidthPixels} × {barcode.HeightPixels} px");
Console.WriteLine($"{barcode.WidthMillimeters:F3} × {barcode.HeightMillimeters:F3} mm");

using Bitmap image = barcode.CreateBitmap();
image.Save("sample.bmp", ImageFormat.Bmp);
```

サンプルの出力は `1272 × 260 px`、`53.848 × 11.007 mm` です。帳票エンジンが PNG のバイト配列を受け取る場合は `png` を直接渡せます。`CreateBitmap()` が返したオブジェクトは使用後に呼び出し側で破棄します。`ConvenienceStoreBarcode` 自体に破棄処理は不要です。

### 43桁から44桁を作る

```csharp
using System;
using ExConvenienceStoreBarcode;

string first43 = "9100000012345678901234567890113012310001234";
int check = ConvenienceStoreBarcode.CalculateCheckDigit(first43);
string digits = first43 + check;
Console.WriteLine(digits);  // 91000000123456789012345678901130123100012342
Console.WriteLine(ConvenienceStoreBarcode.IsValid(digits));  // True
```

### WinForms の PictureBox に表示する

フォームに `PictureBox` を配置して名前を `pictureBox1` にし、次のメソッドをフォームのクラスに追加します。`using ExConvenienceStoreBarcode;` と `using System.Windows.Forms;` をファイル先頭に置きます。

```csharp
private void ShowBarcode(string digits)
{
    var previous = pictureBox1.Image;
    pictureBox1.Image = null;
    previous?.Dispose();

    if (!ConvenienceStoreBarcode.IsValid(digits)) return;
    var barcode = new ConvenienceStoreBarcode(digits);
    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
    pictureBox1.Image = barcode.CreateBitmap();
}

protected override void OnFormClosed(FormClosedEventArgs e)
{
    pictureBox1.Image?.Dispose();
    pictureBox1.Image = null;
    base.OnFormClosed(e);
}
```

この例では表示画像をフォームが所有します。`Zoom` は画面確認用です。印刷には `CreatePng()` または `CreateBitmap()` から取得した元の解像度の画像を使います。

## 公開API

名前空間は `ExConvenienceStoreBarcode`、クラスは [ConvenienceStoreBarcode](ExConvenienceStoreBarcode/Class/ConvenienceStoreBarcode.cs) です。ビルド時に DLL と同名の XML ドキュメントが生成されます。

| コンストラクター・メソッド | 戻り値と動作 |
|---|---|
| `new ConvenienceStoreBarcode(string digits)` | 44桁を検査し、600 dpi のインスタンスを作成 |
| `new ConvenienceStoreBarcode(string digits, int dpi)` | 44桁を検査し、指定解像度で作成 |
| `static bool IsValid(string? digits)` | 形式が有効なら `true`。`null` は `false` |
| `static string? GetValidationError(string? digits)` | 有効なら `null`。それ以外は最初の理由を日本語で返す。検査順は桁数、文字種、識別子、末尾 |
| `static int CalculateCheckDigit(string first43Digits)` | 先頭が `91` の半角数字43桁を受け取り、末尾の数字 `0`～`9` を返す |
| `Bitmap CreateBitmap()` | 新規の白黒1ビット画像を返す。左右の余白あり、目視文字なし |
| `byte[] CreatePng()` | 解像度を記録した PNG のバイト配列を返す。ファイル入出力は行わない |

| 定数・読み取り専用プロパティ | 型 | 意味 | 600 dpi の例 |
|---|---|---|---|
| `DefaultDpi` | `const int` | 既定の解像度 | 600 |
| `SupportedDpis` | `static IReadOnlyList<int>` | 指定できる解像度の昇順一覧 | 300, 400, 480, 600, 1200 |
| `Dpi` | `int` | 水平・垂直の解像度 | 600 |
| `DotsPerModule` | `int` | 最小モジュール幅のドット数 | 4 |
| `QuietZonePixels` | `int` | 片側の白い余白の画素数 | 60 |
| `WidthPixels` / `HeightPixels` | `int` | 余白を含む幅とバーの高さ（px） | 1272 / 260 |
| `WidthMillimeters` / `HeightMillimeters` | `double` | 帳票上の幅と高さ（mm） | 約 53.848 / 11.007 |
| `SymbolCheckCharacter` | `int` | シンボル側のモジュラス103の値（0～102） | サンプルでは 70 |

| 例外 | 発生する条件 |
|---|---|
| `ArgumentNullException` | コンストラクターの `digits` または `CalculateCheckDigit` の `first43Digits` が `null` |
| `ArgumentException` | 桁数、文字種、先頭が不正。コンストラクターでは44桁目の不一致も対象 |
| `ArgumentOutOfRangeException` | `dpi` が対応一覧にない。例として `360` は指定不可 |

コンストラクターは入力文字列を先に検査します。`IsValid` と `GetValidationError` は解像度を検査しません。アプリでは保存先のアクセス拒否や書き込み失敗もダイアログで通知します。

## 符号化の仕様

### 全体チェックデジット

44桁目は入力データの一部です。先頭43桁を左から数えて、奇数番目の数字には3、偶数番目には1を掛けて足し合わせます。

```text
sum = 3 × d1 + d2 + 3 × d3 + d4 + … + 3 × d43
d44 = (10 - (sum % 10)) % 10
```

サンプルでは合計が `268` なので、末尾は `2` です。合計の一の位が `0` なら末尾も `0` です。検査時は入力された44桁目と計算値を比較します。

### シンボルチェックキャラクタ

[Gs1Code128.cs](ExConvenienceStoreBarcode/Class/Gs1Code128.cs) はコードセット C を使います。左から数字を2桁ずつ、先頭の `91` と末尾のチェックデジットを含めて22組に分けます。各組の値は `00`～`99` です。

| 順序 | 内容 | モジュール数 |
|---|---|---:|
| 1 | Start C（値105） | 11 |
| 2 | FNC1（値102） | 11 |
| 3 | 数字22組 | 242 |
| 4 | シンボルチェックキャラクタ | 11 |
| 5 | Stop（値106） | 13 |
| 合計 | 左右の余白を除く | **288** |

先頭の数値ペアを `p1`、最後を `p22` とすると、FNC1 の重みは1、各組の重みは2～23です。

```text
SCC = (105 + 102 × 1 + p1 × 2 + p2 × 3 + … + p22 × 23) % 103
```

サンプルは `9443 % 103 = 70` です。この値はバーの内部にだけ符号化されます。入力の末尾に `70` を付ける必要はありません。識別子の括弧、FNC1、読み取り機器が返すことのある接頭辞 `]C1` も入力に含めません。

### 目視文字

[ガイドライン第6版](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html) の冊子18ページ、図9に沿って、プレビューでは識別子を括弧で囲み、バーの下に2行を表示します。

```text
(91)000000-1234567890123456789011
301231-0-001234-2
```

上段は識別子、企業コード、自由使用欄と再発行区分を合わせた33文字、下段は期限、印紙フラグ、金額、チェックデジットを並べた17文字です。文字数には記号を含みます。帳票側で半角数字8ポイント以上を目安に2行を別途配置します。

## 印刷寸法

モジュールは最も細いバーまたはスペースの幅です。出力は `PixelFormat.Format1bppIndexed`、黒と白の2色です。各バーの幅を整数ドットで描画し、全行に同じビット列を配置します。

[ガイドライン第6版](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html) の冊子17ページと技術編の表4（冊子28ページ）を参照しています。各解像度のリンクから、アプリで生成するものと同じ検証用 PNG を開けます。

| 解像度・出力例 | 最小幅 | 余白（片側） | 画像サイズ | 幅（余白込み） | バーの高さ |
|---|---:|---:|---:|---:|---:|
| [300 dpi](docs/images/sample-300dpi.png) | 2 ドット | 30 px | 636 × 130 px | 53.848 mm | 11.007 mm |
| [400 dpi](docs/images/sample-400dpi.png) | 3 ドット | 40 px | 944 × 174 px | 59.944 mm | 11.049 mm |
| [480 dpi](docs/images/sample-480dpi.png) | 3 ドット | 48 px | 960 × 208 px | 50.800 mm | 11.007 mm |
| [600 dpi](docs/images/sample-600dpi.png) | 4 ドット | 60 px | 1272 × 260 px | 53.848 mm | 11.007 mm |
| [1200 dpi](docs/images/sample-1200dpi.png) | 8 ドット | 120 px | 2544 × 520 px | 53.848 mm | 11.007 mm |

- 左右の白い余白（クワイエットゾーン）は各 2.54 mm です。片側のピクセル数は `dpi / 10` です。
- 幅は `288 × DotsPerModule + 2 × QuietZonePixels` です。1200 dpi では8ドットを採用します。
- 高さはこの実装で 11 mm を基準とし、`ceil(11 × dpi / 25.4)` で整数ピクセルに切り上げます。上下の余白は付きません。
- 寸法は `画素数 × 25.4 / dpi` で求めます。表と画面は小数第3位までの表示です。帳票にはプロパティの値を丸めずに渡します。

### 帳票に配置するとき

1. プリンターの出力解像度に合う画像を作成します。帳票側で幅・高さを指定するときは左右の余白を含む寸法を使用します。ポイント単位なら `mm × 72 / 25.4` で換算できます。
2. 余白をトリミングせず、周囲の枠線や文字が余白に入らないようにします。目視文字の領域は画像の下に確保します。
3. Excel や帳票ソフトの画像圧縮、セル幅に合わせた拡大、ページ単位の自動縮小を避けます。画面のスクリーンショットは印刷に使いません。
4. 実際の用紙とプリンターで余白込みの幅が 60 mm 以内、バーの高さが原則 10 mm 以上であることを実測し、収納代行会社の手順に従って読み取りと印字品質を確認します。

ゆうちょ銀行との併用票など、配置場所に固有の高さ制限がある帳票には特に注意が必要です。第6版の冊子33ページ、図12には縦 10 mm 以下という参考条件も示されています。このライブラリの約 11 mm の出力がそのまま使えるとは限りません。用紙、機種、ドライバーや帳票ソフトを変更した際も再確認が必要です。

## テスト

[Tests](Tests/Tests.cs) は終了コードを返すコンソールプログラムです。リポジトリのルートで次のいずれかを実行します。

```powershell
dotnet run --project .\Tests\Tests.csproj -c Release
```

```powershell
& .\Tests\RunChecks.ps1
```

正常時は入力検証と各解像度の `PASS` を表示し、終了コード `0` を返します。異常時は診断を標準エラーに出力し、コンソールプログラムが `1` を返します。PowerShell スクリプトも失敗を例外で通知します。検証済みの PNG は `Tests/bin/Release/net11.0-windows/Sample_{dpi}dpi.png` に作成され、再実行すると同名の画像が更新されます。

| 検査対象 | 自動テストの内容 |
|---|---|
| 文字列 | `null`、空文字、桁数違い、識別子違い、全角、改行、空白、英字、末尾不一致と例外の型 |
| 計算値 | 末尾 `0`～`9` の計算、シンボルチェックの値 `0`、`70`、`102` |
| 解像度 | 既定値、対応一覧、非対応値の拒否、5種類それぞれのドット幅と実寸 |
| 画像 | 1ビット形式、水平・垂直解像度、画像サイズ、左右の白余白、既知の黒白パターンを全画素で比較 |
| PNG | メモリ上で PNG を再読み込みし、Bitmap と同じ検査を実施 |

### 移行時の追加確認

- 同一の Windows 環境と架空のサンプル番号を使って旧版と新版で PNG を作成し、5種類すべてで SHA-256 が一致しました。異なる OS やエンコーダーでも圧縮後のバイト列が常に同じになることは保証しません。
- 別途 ZXing.Net 0.16.11 で5枚の PNG を読み取り、元の44桁、識別子 `]C1`、先頭の Start C と FNC1、末尾のシンボルチェック値と Stop を確認しました。ZXing.Net は移行時の検証にだけ使用しており、このソリューションの依存関係には含みません。
- さらに、数字ペアの全100通りとシンボルチェック値の全103通りを網羅する架空データ110件を 300 dpi で検査しました。全件でバーの288モジュールが ZXing.Net のエンコーダーと一致し、同ライブラリの `AssumeGS1 = false` で元の44桁を読み戻せました。
- WinForms で解像度の切り替え、内訳表示、クリア、初期値の復元、末尾の追加、不正入力時の表示と保存の無効化を確認しました。保存ダイアログから出力した 600 dpi の画像もライブラリの出力と一致しました。

これらはソフトウェア上の確認です。実物の収納票、プリンター、店舗の読み取り機器を使う試験、および収納代行会社による受入確認は含みません。

### 読み取り結果に制御文字が含まれる場合

ZXing.Net 0.16.11 の検証で、シンボルチェック値が `102` になる次の例では、設定によって読み取り結果の文字列が異なりました。

```text
91000000330000000000000000033130123100012341
```

| 読み取り設定 | この例で得られた文字列 |
|---|---|
| `AssumeGS1 = false` | 元の44桁 |
| `AssumeGS1 = true` | `]C1` ＋ 元の44桁 ＋ 制御文字 GS（`U+001D`） |

この例のバー配列も両エンコーダーで一致しています。読み取り機器やソフトの出力を入力欄へ戻す場合は、識別子や制御文字の出力設定と実際の文字列を確認し、入力用の44桁を区別してください。

## 旧版からの変更点

- Visual C# 2008 / .NET Framework 3.5 から Visual Studio 2026 / .NET 11 に移行しました。SDK 形式のプロジェクトと `.slnx` ソリューションを使用します。
- DLL 名は `ExConvenienceStoreBarcode.dll`、名前空間は `ExConvenienceStoreBarcode` に統一しました。既存の呼び出し側を移行する場合は、ターゲットと参照先、`using` を更新して再ビルドします。.NET Framework 3.5 のアプリにはこの DLL を直接差し替えられません。
- コンストラクター、`IsValid`、画像生成、寸法取得の呼び出し方を維持し、43桁からの計算、エラー理由の取得、シンボルチェック値などを追加しました。
- 旧版独自の配置用構成と共有フォルダーへの自動出力を廃止しました。ビルド結果は各プロジェクトの `bin` 以下に出力します。
- [WinForms のテスト画面](BarcodeTester/MainForm.cs) と [画面デザイナー](BarcodeTester/MainForm.Designer.cs) を追加し、[スクリーンショットと検証用画像](docs/images) を同梱しました。

## 利用条件

このリポジトリにはライセンスを設定していません。利用・変更・再配布の条件は権利者に確認してください。参照したガイドラインは [GS1 Japan の公式案内](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html) から取得できます。

---

<a name="english"></a>

# GS1-128 barcodes for bill payments at Japanese convenience stores

[日本語](#コンビニ収納用-gs1-128-バーコード) · **English**

`ExConvenienceStoreBarcode` is a C# library for Windows. It validates the **44 ASCII digits** on a Japanese convenience store payment slip and generates a 1-bit black-and-white PNG or `Bitmap` with a quiet zone on each side. The included WinForms app shows the individual fields, both check values, and the print dimensions for each supported printer resolution.

![WinForms preview showing all 44 digits, both check values, the 600 dpi barcode, and its dimensions](docs/images/preview.png)

**Try it with the sample.** Open the [solution](ExConvenienceStoreBarcode.slnx) in Visual Studio 2026 and run `BarcodeTester`. Select **PNG を保存…** (Save PNG) to produce the [600 dpi sample image](docs/images/sample-600dpi.png). The two lines of text below the bars are for reference. The saved image contains only the bars, spaces, and quiet zones.

[Setup](#setup) · [Using the app](#using-the-app) · [Data format](#44-digit-data-format) · [Integration examples](#integration-examples) · [Public API](#public-api) · [Encoding](#encoding) · [Print dimensions](#print-dimensions) · [Tests](#tests)

> All examples and screenshots use fictitious data. **形式チェック OK** (Format check passed) means that the length, characters, identifier, and final check digit passed validation. It does not establish that a bill exists or that a store will accept payment.

## Setup

| Item | Details |
|---|---|
| Runtime | Windows with the .NET 11 Desktop Runtime |
| Development | Visual Studio 2026 version 18.12 or later with the **.NET desktop development** workload and the .NET 11 SDK |
| Tested with | Windows x64, Visual Studio Community 2026 versions 18.12.0 and 18.13.1 (MSBuild), .NET SDKs 11.0.100 and 11.0.101 |
| Target | `net11.0-windows`, Any CPU, Debug or Release |
| Dependencies | Windows Forms and System.Drawing from .NET. No additional NuGet packages, barcode fonts, Excel installation, or database required. |

For installation and version compatibility, see Microsoft's [Install .NET on Windows](https://learn.microsoft.com/en-us/dotnet/core/install/windows) and [SDK and Visual Studio support matrix](https://learn.microsoft.com/en-us/dotnet/core/porting/versioning-sdk-msbuild-vs).

### Run from Visual Studio

1. Clone the repository or extract the source archive. Open `ExConvenienceStoreBarcode.slnx`.
2. In Solution Explorer, right-click `BarcodeTester` and choose **Set as Startup Project**.
3. Select `Debug` or `Release` and `Any CPU`. Press **Ctrl + Shift + B** to build.
4. Press **F5** to start debugging or **Ctrl + F5** to run without debugging. To edit the form layout, select `BarcodeTester/MainForm.cs` and press **Shift + F7**.

### Run from PowerShell

Run these commands from the repository root. The build command also restores the projects.

```powershell
dotnet --version
dotnet build .\ExConvenienceStoreBarcode.slnx -c Release
dotnet run --project .\BarcodeTester\BarcodeTester.csproj -c Release --no-build
```

| Project | Purpose | Main Release output |
|---|---|---|
| [BarcodeTester](BarcodeTester/BarcodeTester.csproj) | WinForms test app | `BarcodeTester/bin/Release/net11.0-windows/BarcodeTester.exe` |
| [ExConvenienceStoreBarcode](ExConvenienceStoreBarcode/ExConvenienceStoreBarcode.csproj) | Validation, encoding, and image generation | `ExConvenienceStoreBarcode/bin/Release/net11.0-windows/ExConvenienceStoreBarcode.dll` |
| [Tests](Tests/Tests.csproj) | Console test runner | `Tests/bin/Release/net11.0-windows/Tests.exe` |

To run the compiled app on another PC, install the .NET 11 Desktop Runtime there. Copy the DLLs, `.deps.json`, and `.runtimeconfig.json` from the `BarcodeTester` output directory along with the EXE.

## Using the app

### Enter 44 digits and save the image

The app opens with this sample at **600 dpi**. To try another number, press **Ctrl + A** in **バーコード番号** (Barcode number) and paste all 44 digits without separators. The app uses Japanese labels. The table below gives their English meanings.

```text
91000000123456789012345678901130123100012342
```

| Control or action | What happens |
|---|---|
| Enter or edit the number | The app validates every change. For the sample, the final check digit is `2` and the symbol check character is `70`. |
| 解像度 (dpi) — Resolution | Choose `300`, `400`, `480`, `600`, or `1200`. The pixel dimensions, print dimensions, dots per module, and quiet zone width update together. |
| プレビュー — Preview | Shows the barcode with quiet zones and a suggested layout for the human-readable text. Scaling the preview leaves the print dimensions unchanged. |
| 44桁の内訳 — Field breakdown | Shows positions counted from the left, field names, and original values including leading zeros. You can also save the barcode from this view. |
| 44桁をコピー — Copy 44 digits | Copies the validated number to the Windows clipboard without separators. |
| PNG を保存… — Save PNG | Opens the save dialog. The default filename includes the resolution, for example `GS1-128_600dpi.png`. The app saves the original image at the selected resolution. |
| クリア — Clear | Clears the input and previous results, keeping the current resolution and view. |
| サンプルに戻す — Reset sample | Restores the fictitious 44-digit number, 600 dpi, and the preview. |

The app keeps no input history and does not transmit numbers to external services. Clipboard contents and saved PNGs may remain after you close the app. Take care when handling actual billing data.

### Append a check digit to 43 digits

Remove the final `2` from the sample above, or enter these 43 digits.

```text
9100000012345678901234567890113012310001234
```

When the input consists of 43 ASCII digits starting with `91`, the app displays the calculated digit and shows **チェックデジットを追加** (Append check digit). Select it to append `2` and enable saving.

![The app shows the calculated digit 2 and the button to append it to the 43-digit input](docs/images/check-digit.png)

### Test an invalid check digit

Change the last digit of the sample from `2` to `3`. The app reports that the calculated value is `2` and leaves the input unchanged. Check the first 43 digits against the source before correcting the number.

![An incorrect final digit triggers an error, clears the image and dimensions, and disables copying and saving](docs/images/error.png)

The app also disables saving for the wrong length, full-width digits, spaces, line breaks, hyphens, or the wrong leading identifier. It clears the previous barcode, field values, and dimensions.

## 44-digit data format

The fields follow Table 1 on printed page 16 of the [GS1-128 payment slip guidelines](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html) (6th edition, March 2024, in Japanese), published by GS1 Japan and 日本代理収納サービス協会. Positions start at 1 on the left.

| Positions | Digits | Field | Sample | Meaning |
|---|---:|---|---|---|
| 1–2 | 2 | GS1 Application Identifier | `91` | Fixed at `91` in this library |
| 3–8 | 6 | Bill issuer code | `000000` | The seven-digit GS1 Company Prefix without its leading `4`. The sample uses a dummy value. |
| 9–29 | 21 | User-defined field | `123456789012345678901` | Assigned under the payment collection agreement, for example to identify a billing record |
| 30 | 1 | Reissue indicator | `1` | Distinguishes reissued slips |
| 31–36 | 6 | Payment due date | `301231` | `YYMMDD`, or `999999` when there is no deadline |
| 37 | 1 | Revenue stamp flag | `0` | `0` for no stamp, `1` for a stamp, `2` through `9` reserved |
| 38–43 | 6 | Payment amount | `001234` | In yen. The sample represents 1,234 yen. |
| 44 | 1 | Data check digit | `2` | Calculated from the first 43 digits using modulus 10 |

![Field breakdown at 1200 dpi showing the positions and values of all eight fields in two groups of four](docs/images/details.png)

The library checks that the input contains **exactly 44 ASCII digits**, starts with `91`, and ends with the correct modulus-10 check digit. The calling application must enforce business rules for issuer registration, the user-defined field, duplicate reissues, date validity, stamp requirements, and payment limits.

Keep the number as a string throughout. Converting it to an integer or floating-point value, or treating it as a spreadsheet number, can lose digits or precision. Use parentheses and hyphens only in the human-readable text.

## Integration examples

### Reference the project

Target `net11.0-windows` and enable `UseWindowsForms` in the calling project. In Visual Studio, choose **Add Project Reference** and select `ExConvenienceStoreBarcode`. For a console example, create an `Example` directory in the repository root and save the following as `Example/Example.csproj`.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <Nullable>enable</Nullable>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../ExConvenienceStoreBarcode/ExConvenienceStoreBarcode.csproj" />
  </ItemGroup>
</Project>
```

### Generate an image

Save this code as `Example/Program.cs` and run `dotnet run --project .\Example` from the repository root. The example writes `sample.png` and `sample.bmp` to the current directory. Check for existing files with those names before running it.

```csharp
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using ExConvenienceStoreBarcode;

string digits = "91000000123456789012345678901130123100012342";
if (ConvenienceStoreBarcode.GetValidationError(digits) is string error)
{
    Console.Error.WriteLine(error);
    return;
}

var barcode = new ConvenienceStoreBarcode(digits, 600);
byte[] png = barcode.CreatePng();
File.WriteAllBytes("sample.png", png);

Console.WriteLine($"{barcode.WidthPixels} × {barcode.HeightPixels} px");
Console.WriteLine($"{barcode.WidthMillimeters:F3} × {barcode.HeightMillimeters:F3} mm");

using Bitmap image = barcode.CreateBitmap();
image.Save("sample.bmp", ImageFormat.Bmp);
```

The sample produces a `1272 × 260 px` image measuring `53.848 × 11.007 mm`. If your reporting engine accepts PNG bytes, pass `png` directly. The caller owns the `Bitmap` returned by `CreateBitmap()` and must dispose of it after use. The `ConvenienceStoreBarcode` instance needs no disposal.

### Build a 44-digit number from 43 digits

```csharp
using System;
using ExConvenienceStoreBarcode;

string first43 = "9100000012345678901234567890113012310001234";
int check = ConvenienceStoreBarcode.CalculateCheckDigit(first43);
string digits = first43 + check;
Console.WriteLine(digits);  // 91000000123456789012345678901130123100012342
Console.WriteLine(ConvenienceStoreBarcode.IsValid(digits));  // True
```

### Display the barcode in a WinForms PictureBox

Add a `PictureBox` named `pictureBox1` to the form. Place `using ExConvenienceStoreBarcode;` and `using System.Windows.Forms;` at the top of the file, then add these methods to the form class.

```csharp
private void ShowBarcode(string digits)
{
    var previous = pictureBox1.Image;
    pictureBox1.Image = null;
    previous?.Dispose();

    if (!ConvenienceStoreBarcode.IsValid(digits)) return;
    var barcode = new ConvenienceStoreBarcode(digits);
    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
    pictureBox1.Image = barcode.CreateBitmap();
}

protected override void OnFormClosed(FormClosedEventArgs e)
{
    pictureBox1.Image?.Dispose();
    pictureBox1.Image = null;
    base.OnFormClosed(e);
}
```

The form owns the image in this example. Use `Zoom` for the onscreen preview. For printing, use the original image from `CreatePng()` or `CreateBitmap()` at the selected resolution.

## Public API

The [ConvenienceStoreBarcode](ExConvenienceStoreBarcode/Class/ConvenienceStoreBarcode.cs) class is in the `ExConvenienceStoreBarcode` namespace. The build produces an XML documentation file with the same base name as the DLL.

| Constructor or method | Behavior |
|---|---|
| `new ConvenienceStoreBarcode(string digits)` | Validates all 44 digits and creates an instance at 600 dpi. |
| `new ConvenienceStoreBarcode(string digits, int dpi)` | Validates all 44 digits and creates an instance at the specified resolution. |
| `static bool IsValid(string? digits)` | Returns `true` for valid input and `false` for invalid input, including `null`. |
| `static string? GetValidationError(string? digits)` | Returns `null` on success or the first error message in Japanese. Checks length, character set, identifier, and check digit in that order. |
| `static int CalculateCheckDigit(string first43Digits)` | Accepts 43 ASCII digits starting with `91` and returns the final digit from `0` to `9`. |
| `Bitmap CreateBitmap()` | Returns a new 1-bit black-and-white bitmap with quiet zones and no human-readable text. |
| `byte[] CreatePng()` | Returns PNG bytes with resolution metadata. Performs no file I/O. |

| Constant or read-only property | Type | Meaning | Example at 600 dpi |
|---|---|---|---|
| `DefaultDpi` | `const int` | Default resolution | 600 |
| `SupportedDpis` | `static IReadOnlyList<int>` | Supported resolutions in ascending order | 300, 400, 480, 600, 1200 |
| `Dpi` | `int` | Horizontal and vertical resolution | 600 |
| `DotsPerModule` | `int` | Printer dots per narrowest bar or space | 4 |
| `QuietZonePixels` | `int` | Width of one quiet zone in pixels | 60 |
| `WidthPixels` / `HeightPixels` | `int` | Width including both quiet zones and height of the bars in pixels | 1272 / 260 |
| `WidthMillimeters` / `HeightMillimeters` | `double` | Physical width and height on the slip in mm | Approx. 53.848 / 11.007 |
| `SymbolCheckCharacter` | `int` | Modulus-103 check value in the symbol, from 0 to 102 | 70 for the sample |

| Exception | When it occurs |
|---|---|
| `ArgumentNullException` | The constructor receives `null` for `digits`, or `CalculateCheckDigit` receives `null` for `first43Digits`. |
| `ArgumentException` | The length, character set, or leading identifier is invalid. The constructor also rejects an incorrect 44th digit. |
| `ArgumentOutOfRangeException` | The specified `dpi` is unsupported, for example `360`. |

The constructor validates the string before checking the resolution. `IsValid` and `GetValidationError` only check the string. The app displays a dialog if it cannot access the destination or write the file.

## Encoding

### Data check digit

Digit 44 is part of the input. Number the first 43 digits from the left, starting at 1. Multiply digits in odd positions by 3 and digits in even positions by 1, then add the products.

```text
sum = 3 × d1 + d2 + 3 × d3 + d4 + … + 3 × d43
d44 = (10 - (sum % 10)) % 10
```

The sum for the sample is `268`, giving a final digit of `2`. If the sum ends in `0`, the check digit is `0`. Validation compares the calculated digit with the supplied 44th digit.

### Symbol check character

[Gs1Code128.cs](ExConvenienceStoreBarcode/Class/Gs1Code128.cs) uses Code Set C. It splits all 44 digits into 22 pairs from the left, including the initial `91` and the final data check digit. Each pair has a value from `00` to `99`.

| Order | Component | Modules |
|---|---|---:|
| 1 | Start C (value 105) | 11 |
| 2 | FNC1 (value 102) | 11 |
| 3 | 22 digit pairs | 242 |
| 4 | Symbol check character | 11 |
| 5 | Stop (value 106) | 13 |
| Total | Excluding both quiet zones | **288** |

Let `p1` be the first pair and `p22` the last. FNC1 has a weight of 1. The digit pairs have weights from 2 through 23.

```text
SCC = (105 + 102 × 1 + p1 × 2 + p2 × 3 + … + p22 × 23) % 103
```

For the sample, `9443 % 103 = 70`. The encoder places this value inside the symbol. Do not append `70` to the input. Also omit the parentheses around the identifier, FNC1, and the `]C1` prefix that some readers return.

### Human-readable text

The preview encloses the identifier in parentheses and displays two lines below the bars, following Figure 9 on printed page 18 of the [6th edition of the guidelines](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html).

```text
(91)000000-1234567890123456789011
301231-0-001234-2
```

The first line contains the identifier, issuer code, user-defined field, and reissue indicator. The second contains the due date, revenue stamp flag, amount, and data check digit. Including punctuation, the two lines contain 33 and 17 characters respectively. Place these lines separately on the payment slip using half-width digits at 8 points or larger.

## Print dimensions

One module is the width of the narrowest bar or space. The image uses `PixelFormat.Format1bppIndexed` with a black-and-white palette. The encoder draws bars using whole printer dots and repeats the same bit pattern on every row.

The dimensions are based on printed page 17 and Table 4 in the technical supplement on printed page 28 of the [6th edition of the guidelines](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html). Select a resolution below to open the corresponding sample PNG.

| Resolution and sample | Dots per module | Quiet zone per side | Image size | Width including quiet zones | Bar height |
|---|---:|---:|---:|---:|---:|
| [300 dpi](docs/images/sample-300dpi.png) | 2 | 30 px | 636 × 130 px | 53.848 mm | 11.007 mm |
| [400 dpi](docs/images/sample-400dpi.png) | 3 | 40 px | 944 × 174 px | 59.944 mm | 11.049 mm |
| [480 dpi](docs/images/sample-480dpi.png) | 3 | 48 px | 960 × 208 px | 50.800 mm | 11.007 mm |
| [600 dpi](docs/images/sample-600dpi.png) | 4 | 60 px | 1272 × 260 px | 53.848 mm | 11.007 mm |
| [1200 dpi](docs/images/sample-1200dpi.png) | 8 | 120 px | 2544 × 520 px | 53.848 mm | 11.007 mm |

- Each white margin, or quiet zone, is 2.54 mm wide. Its width in pixels is `dpi / 10`.
- Image width in pixels is `288 × DotsPerModule + 2 × QuietZonePixels`. At 1200 dpi, the library uses 8 dots per module.
- This implementation targets a bar height of 11 mm and rounds up to whole pixels using `ceil(11 × dpi / 25.4)`. It adds no top or bottom margin.
- Convert a pixel dimension to millimeters using `pixels × 25.4 / dpi`. The table and app show three decimal places. Pass the unrounded property values to the reporting engine.

### Place the barcode on a payment slip

1. Generate the image at the printer's output resolution. Use the full image dimensions, including both quiet zones, in the layout. For dimensions in points, use `mm × 72 / 25.4`.
2. Preserve the white margins. Keep borders and text outside them, and reserve space below the image for both lines of human-readable text.
3. Disable image compression, stretching to fit a cell, and automatic page scaling in Excel or your reporting software. Print the generated image directly. Screenshots are for reference only.
4. Measure the output on the intended printer and paper. The total width including quiet zones should be at most 60 mm, and the bars should generally be at least 10 mm high. Follow the payment collection provider's procedures for testing readability and print quality.

Some layouts, including slips also accepted by Japan Post Bank, have additional height limits in specific areas. Figure 12 on printed page 33 of the 6th edition gives a reference limit of 10 mm in height. The library's approximately 11 mm output may exceed that limit. Check the layout again whenever you change paper, printer, driver, or reporting software.

## Tests

[Tests](Tests/Tests.cs) is a console test runner. Run either command from the repository root.

```powershell
dotnet run --project .\Tests\Tests.csproj -c Release
```

```powershell
& .\Tests\RunChecks.ps1
```

On success the runner prints `PASS` for input validation and each resolution, then exits with code `0`. On failure it writes diagnostics to standard error and exits with code `1`. The PowerShell wrapper also throws on failure. Each run writes the verified PNGs to `Tests/bin/Release/net11.0-windows/Sample_{dpi}dpi.png`, replacing previous files of the same name.

| Area | Automated checks |
|---|---|
| Input | `null`, empty strings, wrong lengths or identifiers, full-width digits, line breaks, spaces, letters, incorrect final digits, and exception types |
| Check values | Data check digits `0` through `9` and symbol check values `0`, `70`, and `102` |
| Resolution | Default, supported list, rejection of unsupported values, module widths, and physical dimensions at all five resolutions |
| Image | 1-bit format, horizontal and vertical resolution, pixel dimensions, quiet zones, and every pixel against a known black-and-white pattern |
| PNG | Decoding the PNG in memory and repeating the bitmap checks |

### Additional checks during migration

- The original and updated versions generated PNGs from the same fictitious sample on the same Windows system. SHA-256 hashes matched at all five resolutions. Different operating systems or encoders may produce different compressed bytes.
- A separate check with ZXing.Net 0.16.11 decoded all five PNGs and confirmed the 44 digits, the `]C1` symbology identifier, Start C, FNC1, the symbol check value, and Stop. ZXing.Net was used only for verification. The solution has no dependency on it.
- A further 110 synthetic cases at 300 dpi covered all 100 digit pairs and all 103 symbol check values. All 288 modules matched the ZXing.Net encoder in every case. With `AssumeGS1 = false`, the decoder returned the original 44 digits for every case.
- WinForms checks covered switching resolutions, viewing the fields, clearing input, restoring the sample, appending a check digit, and disabling output for invalid input. A 600 dpi PNG saved through the dialog matched the library output.

These checks cover software behavior. Physical payment slips, printers, in-store scanners, and acceptance by a payment collection provider remain untested.

### When a reader returns control characters

In the ZXing.Net 0.16.11 check, the following input produced a symbol check value of `102`. The decoded string depended on the reader setting.

```text
91000000330000000000000000033130123100012341
```

| Reader setting | Result for this example |
|---|---|
| `AssumeGS1 = false` | Original 44 digits |
| `AssumeGS1 = true` | `]C1` + original 44 digits + the GS control character (`U+001D`) |

Both encoders produced the same bar pattern for this example. Before pasting scanner output into the app, check the reader's settings and the actual output for a symbology identifier or control characters. Supply only the 44 data digits.

## Changes from the previous version

- The project moved from Visual C# 2008 and .NET Framework 3.5 to Visual Studio 2026 and .NET 11. It now uses SDK-style projects and a `.slnx` solution.
- The assembly is `ExConvenienceStoreBarcode.dll` and the namespace is `ExConvenienceStoreBarcode`. To migrate an existing caller, update its target framework, project reference, and `using` directive, then rebuild. A .NET Framework 3.5 application cannot use the new DLL as a direct replacement.
- The existing constructors, `IsValid`, image generation methods, and dimension properties retain their calling conventions. The library now also calculates the final digit from 43 digits, reports validation errors, and exposes the symbol check value.
- The previous deployment configuration and automatic output to a shared directory have been removed. Each project writes its build output under its own `bin` directory.
- The repository includes a [WinForms test app](BarcodeTester/MainForm.cs), its [designer file](BarcodeTester/MainForm.Designer.cs), and [screenshots and sample images](docs/images).

## License and terms of use

This repository has no license. Contact the rights holder about permission to use, modify, or redistribute the code. The referenced guidelines are available from [GS1 Japan](https://www.gs1jp.org/standard/barcode/gs1-128/payment_service.html).
