namespace BarcodeTester;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        workspace = new Panel();
        inputCard = new CardPanel();
        inputFrame = new CardPanel();
        digitsBox = new TextBox();
        digitsTitle = new Label();
        countLabel = new Label();
        addButton = new Button();
        clearButton = new Button();
        checkLabel = new Label();
        statusLabel = new Label();
        outputCard = new CardPanel();
        previewTab = new RadioButton();
        detailsTab = new RadioButton();
        dpiLabel = new Label();
        resolutions = new Panel();
        dpi300 = new RadioButton();
        dpi400 = new RadioButton();
        dpi480 = new RadioButton();
        dpi600 = new RadioButton();
        dpi1200 = new RadioButton();
        preview = new BarcodePreview();
        fieldsTable = new TableLayoutPanel();
        emptyLabel = new Label();
        separator = new Panel();
        metricsTable = new TableLayoutPanel();
        pixelTitle = new Label();
        pixelValue = new Label();
        sizeTitle = new Label();
        sizeValue = new Label();
        moduleTitle = new Label();
        moduleValue = new Label();
        quietTitle = new Label();
        quietValue = new Label();
        mark = new BarcodeMark();
        titleLabel = new Label();
        formatLabel = new Label();
        resetButton = new Button();
        feedbackLabel = new Label();
        copyButton = new Button();
        saveButton = new Button();
        workspace.SuspendLayout();
        inputCard.SuspendLayout();
        inputFrame.SuspendLayout();
        outputCard.SuspendLayout();
        resolutions.SuspendLayout();
        fieldsTable.SuspendLayout();
        metricsTable.SuspendLayout();
        SuspendLayout();
        //
        // workspace
        //
        workspace.Location = new Point(0, 0);
        workspace.Name = "workspace";
        workspace.Size = new Size(904, 664);
        workspace.TabIndex = 0;
        workspace.Dock = DockStyle.Fill;
        workspace.MinimumSize = new Size(904, 664);
        workspace.Controls.Add(inputCard);
        workspace.Controls.Add(outputCard);
        workspace.Controls.Add(mark);
        workspace.Controls.Add(titleLabel);
        workspace.Controls.Add(formatLabel);
        workspace.Controls.Add(resetButton);
        workspace.Controls.Add(feedbackLabel);
        workspace.Controls.Add(copyButton);
        workspace.Controls.Add(saveButton);
        //
        // inputCard
        //
        inputCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        inputCard.Location = new Point(24, 76);
        inputCard.Name = "inputCard";
        inputCard.Size = new Size(856, 148);
        inputCard.TabIndex = 0;
        inputCard.BackColor = Color.White;
        inputCard.Controls.Add(inputFrame);
        inputCard.Controls.Add(digitsTitle);
        inputCard.Controls.Add(countLabel);
        inputCard.Controls.Add(addButton);
        inputCard.Controls.Add(clearButton);
        inputCard.Controls.Add(checkLabel);
        inputCard.Controls.Add(statusLabel);
        //
        // inputFrame
        //
        inputFrame.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        inputFrame.Location = new Point(22, 48);
        inputFrame.Name = "inputFrame";
        inputFrame.Size = new Size(812, 52);
        inputFrame.TabIndex = 0;
        inputFrame.BackColor = Color.FromArgb(245, 248, 253);
        inputFrame.Controls.Add(digitsBox);
        //
        // digitsBox
        //
        digitsBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        digitsBox.Location = new Point(10, 10);
        digitsBox.Name = "digitsBox";
        digitsBox.Size = new Size(792, 34);
        digitsBox.TabIndex = 0;
        digitsBox.AccessibleName = "バーコード番号";
        digitsBox.BackColor = Color.FromArgb(245, 248, 253);
        digitsBox.BorderStyle = BorderStyle.None;
        digitsBox.Font = new Font("Consolas", 19F);
        digitsBox.ForeColor = Color.FromArgb(21, 39, 67);
        digitsBox.ImeMode = ImeMode.Disable;
        digitsBox.Multiline = true;
        digitsBox.TextAlign = HorizontalAlignment.Center;
        digitsBox.WordWrap = false;
        //
        // digitsTitle
        //
        digitsTitle.Location = new Point(20, 11);
        digitsTitle.Name = "digitsTitle";
        digitsTitle.Size = new Size(130, 32);
        digitsTitle.TabIndex = 1;
        digitsTitle.Font = new Font("Yu Gothic UI", 11.5F, FontStyle.Bold);
        digitsTitle.ForeColor = Color.FromArgb(21, 39, 67);
        digitsTitle.Text = "バーコード番号";
        digitsTitle.TextAlign = ContentAlignment.MiddleLeft;
        //
        // countLabel
        //
        countLabel.Location = new Point(151, 11);
        countLabel.Name = "countLabel";
        countLabel.Size = new Size(150, 32);
        countLabel.TabIndex = 2;
        countLabel.Font = new Font("Yu Gothic UI", 10.5F);
        countLabel.ForeColor = Color.FromArgb(82, 100, 126);
        countLabel.Text = "0 / 44 桁";
        countLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // addButton
        //
        addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addButton.Location = new Point(565, 10);
        addButton.Name = "addButton";
        addButton.Size = new Size(181, 32);
        addButton.TabIndex = 3;
        addButton.BackColor = Color.White;
        addButton.Cursor = Cursors.Hand;
        addButton.FlatAppearance.BorderColor = Color.FromArgb(32, 84, 198);
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 243, 255);
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Yu Gothic UI", 10F, FontStyle.Bold);
        addButton.ForeColor = Color.FromArgb(32, 84, 198);
        addButton.Text = "チェックデジットを追加";
        addButton.UseVisualStyleBackColor = false;
        addButton.Visible = false;
        addButton.Click += AddButton_Click;
        //
        // clearButton
        //
        clearButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        clearButton.Location = new Point(760, 10);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(74, 32);
        clearButton.TabIndex = 4;
        clearButton.BackColor = Color.White;
        clearButton.Cursor = Cursors.Hand;
        clearButton.FlatAppearance.BorderColor = Color.FromArgb(32, 84, 198);
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 243, 255);
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Yu Gothic UI", 10F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(32, 84, 198);
        clearButton.Text = "クリア";
        clearButton.UseVisualStyleBackColor = false;
        clearButton.Click += ClearButton_Click;
        //
        // checkLabel
        //
        checkLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        checkLabel.Location = new Point(445, 104);
        checkLabel.Name = "checkLabel";
        checkLabel.Size = new Size(390, 32);
        checkLabel.TabIndex = 5;
        checkLabel.Font = new Font("Yu Gothic UI", 10F);
        checkLabel.ForeColor = Color.FromArgb(82, 100, 126);
        checkLabel.Text = "";
        checkLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // statusLabel
        //
        statusLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        statusLabel.Location = new Point(20, 104);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(418, 32);
        statusLabel.TabIndex = 6;
        statusLabel.Font = new Font("Yu Gothic UI", 10F, FontStyle.Bold);
        statusLabel.ForeColor = Color.FromArgb(82, 100, 126);
        statusLabel.Text = "";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // outputCard
        //
        outputCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        outputCard.Location = new Point(24, 240);
        outputCard.Name = "outputCard";
        outputCard.Size = new Size(856, 348);
        outputCard.TabIndex = 1;
        outputCard.BackColor = Color.White;
        outputCard.Controls.Add(previewTab);
        outputCard.Controls.Add(detailsTab);
        outputCard.Controls.Add(dpiLabel);
        outputCard.Controls.Add(resolutions);
        outputCard.Controls.Add(preview);
        outputCard.Controls.Add(fieldsTable);
        outputCard.Controls.Add(emptyLabel);
        outputCard.Controls.Add(separator);
        outputCard.Controls.Add(metricsTable);
        //
        // previewTab
        //
        previewTab.Location = new Point(22, 16);
        previewTab.Name = "previewTab";
        previewTab.Size = new Size(112, 34);
        previewTab.TabIndex = 0;
        previewTab.Appearance = Appearance.Button;
        previewTab.BackColor = Color.White;
        previewTab.Cursor = Cursors.Hand;
        previewTab.FlatAppearance.BorderSize = 0;
        previewTab.FlatAppearance.CheckedBackColor = Color.FromArgb(224, 235, 255);
        previewTab.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        previewTab.FlatStyle = FlatStyle.Flat;
        previewTab.Font = new Font("Yu Gothic UI", 10.5F, FontStyle.Bold);
        previewTab.ForeColor = Color.FromArgb(82, 100, 126);
        previewTab.Text = "プレビュー";
        previewTab.TextAlign = ContentAlignment.MiddleCenter;
        previewTab.UseVisualStyleBackColor = false;
        //
        // detailsTab
        //
        detailsTab.Location = new Point(140, 16);
        detailsTab.Name = "detailsTab";
        detailsTab.Size = new Size(120, 34);
        detailsTab.TabIndex = 1;
        detailsTab.Appearance = Appearance.Button;
        detailsTab.BackColor = Color.White;
        detailsTab.Cursor = Cursors.Hand;
        detailsTab.FlatAppearance.BorderSize = 0;
        detailsTab.FlatAppearance.CheckedBackColor = Color.FromArgb(224, 235, 255);
        detailsTab.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        detailsTab.FlatStyle = FlatStyle.Flat;
        detailsTab.Font = new Font("Yu Gothic UI", 10.5F, FontStyle.Bold);
        detailsTab.ForeColor = Color.FromArgb(82, 100, 126);
        detailsTab.Text = "44桁の内訳";
        detailsTab.TextAlign = ContentAlignment.MiddleCenter;
        detailsTab.UseVisualStyleBackColor = false;
        //
        // dpiLabel
        //
        dpiLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        dpiLabel.Location = new Point(392, 16);
        dpiLabel.Name = "dpiLabel";
        dpiLabel.Size = new Size(115, 34);
        dpiLabel.TabIndex = 2;
        dpiLabel.Font = new Font("Yu Gothic UI", 10F, FontStyle.Bold);
        dpiLabel.ForeColor = Color.FromArgb(82, 100, 126);
        dpiLabel.Text = "解像度 (dpi)";
        dpiLabel.TextAlign = ContentAlignment.MiddleRight;
        //
        // resolutions
        //
        resolutions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        resolutions.Location = new Point(521, 16);
        resolutions.Name = "resolutions";
        resolutions.Size = new Size(313, 34);
        resolutions.TabIndex = 3;
        resolutions.AccessibleName = "解像度 (dpi)";
        resolutions.Controls.Add(dpi300);
        resolutions.Controls.Add(dpi400);
        resolutions.Controls.Add(dpi480);
        resolutions.Controls.Add(dpi600);
        resolutions.Controls.Add(dpi1200);
        //
        // dpi300
        //
        dpi300.Location = new Point(0, 0);
        dpi300.Name = "dpi300";
        dpi300.Size = new Size(61, 34);
        dpi300.TabIndex = 0;
        dpi300.Appearance = Appearance.Button;
        dpi300.BackColor = Color.White;
        dpi300.Cursor = Cursors.Hand;
        dpi300.FlatAppearance.BorderSize = 0;
        dpi300.FlatAppearance.CheckedBackColor = Color.FromArgb(32, 84, 198);
        dpi300.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        dpi300.FlatStyle = FlatStyle.Flat;
        dpi300.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dpi300.ForeColor = Color.FromArgb(82, 100, 126);
        dpi300.Text = "300";
        dpi300.TextAlign = ContentAlignment.MiddleCenter;
        dpi300.UseVisualStyleBackColor = false;
        //
        // dpi400
        //
        dpi400.Location = new Point(63, 0);
        dpi400.Name = "dpi400";
        dpi400.Size = new Size(61, 34);
        dpi400.TabIndex = 1;
        dpi400.Appearance = Appearance.Button;
        dpi400.BackColor = Color.White;
        dpi400.Cursor = Cursors.Hand;
        dpi400.FlatAppearance.BorderSize = 0;
        dpi400.FlatAppearance.CheckedBackColor = Color.FromArgb(32, 84, 198);
        dpi400.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        dpi400.FlatStyle = FlatStyle.Flat;
        dpi400.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dpi400.ForeColor = Color.FromArgb(82, 100, 126);
        dpi400.Text = "400";
        dpi400.TextAlign = ContentAlignment.MiddleCenter;
        dpi400.UseVisualStyleBackColor = false;
        //
        // dpi480
        //
        dpi480.Location = new Point(126, 0);
        dpi480.Name = "dpi480";
        dpi480.Size = new Size(61, 34);
        dpi480.TabIndex = 2;
        dpi480.Appearance = Appearance.Button;
        dpi480.BackColor = Color.White;
        dpi480.Cursor = Cursors.Hand;
        dpi480.FlatAppearance.BorderSize = 0;
        dpi480.FlatAppearance.CheckedBackColor = Color.FromArgb(32, 84, 198);
        dpi480.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        dpi480.FlatStyle = FlatStyle.Flat;
        dpi480.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dpi480.ForeColor = Color.FromArgb(82, 100, 126);
        dpi480.Text = "480";
        dpi480.TextAlign = ContentAlignment.MiddleCenter;
        dpi480.UseVisualStyleBackColor = false;
        //
        // dpi600
        //
        dpi600.Location = new Point(189, 0);
        dpi600.Name = "dpi600";
        dpi600.Size = new Size(61, 34);
        dpi600.TabIndex = 3;
        dpi600.Appearance = Appearance.Button;
        dpi600.BackColor = Color.White;
        dpi600.Cursor = Cursors.Hand;
        dpi600.FlatAppearance.BorderSize = 0;
        dpi600.FlatAppearance.CheckedBackColor = Color.FromArgb(32, 84, 198);
        dpi600.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        dpi600.FlatStyle = FlatStyle.Flat;
        dpi600.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dpi600.ForeColor = Color.FromArgb(82, 100, 126);
        dpi600.Text = "600";
        dpi600.TextAlign = ContentAlignment.MiddleCenter;
        dpi600.UseVisualStyleBackColor = false;
        //
        // dpi1200
        //
        dpi1200.Location = new Point(252, 0);
        dpi1200.Name = "dpi1200";
        dpi1200.Size = new Size(61, 34);
        dpi1200.TabIndex = 4;
        dpi1200.Appearance = Appearance.Button;
        dpi1200.BackColor = Color.White;
        dpi1200.Cursor = Cursors.Hand;
        dpi1200.FlatAppearance.BorderSize = 0;
        dpi1200.FlatAppearance.CheckedBackColor = Color.FromArgb(32, 84, 198);
        dpi1200.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 244, 254);
        dpi1200.FlatStyle = FlatStyle.Flat;
        dpi1200.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        dpi1200.ForeColor = Color.FromArgb(82, 100, 126);
        dpi1200.Text = "1200";
        dpi1200.TextAlign = ContentAlignment.MiddleCenter;
        dpi1200.UseVisualStyleBackColor = false;
        //
        // preview
        //
        preview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        preview.Location = new Point(22, 63);
        preview.Name = "preview";
        preview.Size = new Size(812, 196);
        preview.TabIndex = 4;
        preview.AccessibleName = "プレビューと目視文字";
        preview.BackColor = Color.White;
        preview.ForeColor = Color.FromArgb(21, 39, 67);
        preview.Font = new Font("Consolas", 12F);
        preview.TabStop = false;
        //
        // fieldsTable
        //
        fieldsTable.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        fieldsTable.Location = new Point(22, 66);
        fieldsTable.Name = "fieldsTable";
        fieldsTable.Size = new Size(812, 186);
        fieldsTable.TabIndex = 5;
        fieldsTable.AccessibleName = "番号の各項目と桁位置";
        fieldsTable.ColumnCount = 6;
        fieldsTable.RowCount = 4;
        fieldsTable.Visible = false;
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7F));
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 7F));
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        fieldsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
        fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        fieldsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
        //
        // emptyLabel
        //
        emptyLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        emptyLabel.Location = new Point(22, 63);
        emptyLabel.Name = "emptyLabel";
        emptyLabel.Size = new Size(812, 196);
        emptyLabel.TabIndex = 6;
        emptyLabel.Font = new Font("Yu Gothic UI", 11F);
        emptyLabel.ForeColor = Color.FromArgb(82, 100, 126);
        emptyLabel.Text = "";
        emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
        emptyLabel.Visible = false;
        //
        // separator
        //
        separator.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        separator.Location = new Point(22, 272);
        separator.Name = "separator";
        separator.Size = new Size(812, 1);
        separator.TabIndex = 7;
        separator.BackColor = Color.FromArgb(222, 229, 240);
        //
        // metricsTable
        //
        metricsTable.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        metricsTable.Location = new Point(22, 280);
        metricsTable.Name = "metricsTable";
        metricsTable.Size = new Size(812, 54);
        metricsTable.TabIndex = 8;
        metricsTable.ColumnCount = 4;
        metricsTable.RowCount = 2;
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
        metricsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
        metricsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
        metricsTable.Controls.Add(pixelTitle, 0, 0);
        metricsTable.Controls.Add(pixelValue, 0, 1);
        metricsTable.Controls.Add(sizeTitle, 1, 0);
        metricsTable.Controls.Add(sizeValue, 1, 1);
        metricsTable.Controls.Add(moduleTitle, 2, 0);
        metricsTable.Controls.Add(moduleValue, 2, 1);
        metricsTable.Controls.Add(quietTitle, 3, 0);
        metricsTable.Controls.Add(quietValue, 3, 1);
        //
        // pixelTitle
        //
        pixelTitle.Location = new Point(0, 0);
        pixelTitle.Name = "pixelTitle";
        pixelTitle.Size = new Size(180, 24);
        pixelTitle.TabIndex = 0;
        pixelTitle.Font = new Font("Yu Gothic UI", 9.5F);
        pixelTitle.ForeColor = Color.FromArgb(82, 100, 126);
        pixelTitle.Text = "画像サイズ";
        pixelTitle.TextAlign = ContentAlignment.MiddleLeft;
        pixelTitle.Dock = DockStyle.Fill;
        pixelTitle.Margin = Padding.Empty;
        //
        // pixelValue
        //
        pixelValue.Location = new Point(0, 24);
        pixelValue.Name = "pixelValue";
        pixelValue.Size = new Size(180, 30);
        pixelValue.TabIndex = 1;
        pixelValue.Font = new Font("Yu Gothic UI", 11.5F, FontStyle.Bold);
        pixelValue.ForeColor = Color.FromArgb(21, 39, 67);
        pixelValue.Text = "—";
        pixelValue.TextAlign = ContentAlignment.MiddleLeft;
        pixelValue.Dock = DockStyle.Fill;
        pixelValue.Margin = Padding.Empty;
        //
        // sizeTitle
        //
        sizeTitle.Location = new Point(196, 0);
        sizeTitle.Name = "sizeTitle";
        sizeTitle.Size = new Size(230, 24);
        sizeTitle.TabIndex = 2;
        sizeTitle.Font = new Font("Yu Gothic UI", 9.5F);
        sizeTitle.ForeColor = Color.FromArgb(82, 100, 126);
        sizeTitle.Text = "印刷寸法（余白込み）";
        sizeTitle.TextAlign = ContentAlignment.MiddleLeft;
        sizeTitle.Dock = DockStyle.Fill;
        sizeTitle.Margin = Padding.Empty;
        //
        // sizeValue
        //
        sizeValue.Location = new Point(196, 24);
        sizeValue.Name = "sizeValue";
        sizeValue.Size = new Size(230, 30);
        sizeValue.TabIndex = 3;
        sizeValue.Font = new Font("Yu Gothic UI", 11.5F, FontStyle.Bold);
        sizeValue.ForeColor = Color.FromArgb(21, 39, 67);
        sizeValue.Text = "—";
        sizeValue.TextAlign = ContentAlignment.MiddleLeft;
        sizeValue.Dock = DockStyle.Fill;
        sizeValue.Margin = Padding.Empty;
        //
        // moduleTitle
        //
        moduleTitle.Location = new Point(453, 0);
        moduleTitle.Name = "moduleTitle";
        moduleTitle.Size = new Size(150, 24);
        moduleTitle.TabIndex = 4;
        moduleTitle.Font = new Font("Yu Gothic UI", 9.5F);
        moduleTitle.ForeColor = Color.FromArgb(82, 100, 126);
        moduleTitle.Text = "最小モジュール幅";
        moduleTitle.TextAlign = ContentAlignment.MiddleLeft;
        moduleTitle.Dock = DockStyle.Fill;
        moduleTitle.Margin = Padding.Empty;
        //
        // moduleValue
        //
        moduleValue.Location = new Point(453, 24);
        moduleValue.Name = "moduleValue";
        moduleValue.Size = new Size(150, 30);
        moduleValue.TabIndex = 5;
        moduleValue.Font = new Font("Yu Gothic UI", 11.5F, FontStyle.Bold);
        moduleValue.ForeColor = Color.FromArgb(21, 39, 67);
        moduleValue.Text = "—";
        moduleValue.TextAlign = ContentAlignment.MiddleLeft;
        moduleValue.Dock = DockStyle.Fill;
        moduleValue.Margin = Padding.Empty;
        //
        // quietTitle
        //
        quietTitle.Location = new Point(621, 0);
        quietTitle.Name = "quietTitle";
        quietTitle.Size = new Size(191, 24);
        quietTitle.TabIndex = 6;
        quietTitle.Font = new Font("Yu Gothic UI", 9.5F);
        quietTitle.ForeColor = Color.FromArgb(82, 100, 126);
        quietTitle.Text = "左右の余白（片側）";
        quietTitle.TextAlign = ContentAlignment.MiddleLeft;
        quietTitle.Dock = DockStyle.Fill;
        quietTitle.Margin = Padding.Empty;
        //
        // quietValue
        //
        quietValue.Location = new Point(621, 24);
        quietValue.Name = "quietValue";
        quietValue.Size = new Size(191, 30);
        quietValue.TabIndex = 7;
        quietValue.Font = new Font("Yu Gothic UI", 11.5F, FontStyle.Bold);
        quietValue.ForeColor = Color.FromArgb(21, 39, 67);
        quietValue.Text = "—";
        quietValue.TextAlign = ContentAlignment.MiddleLeft;
        quietValue.Dock = DockStyle.Fill;
        quietValue.Margin = Padding.Empty;
        //
        // mark
        //
        mark.Location = new Point(24, 16);
        mark.Name = "mark";
        mark.Size = new Size(44, 44);
        mark.TabIndex = 2;
        mark.ForeColor = Color.FromArgb(32, 84, 198);
        mark.TabStop = false;
        //
        // titleLabel
        //
        titleLabel.Location = new Point(79, 11);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(216, 54);
        titleLabel.TabIndex = 3;
        titleLabel.Font = new Font("Yu Gothic UI", 17F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(21, 39, 67);
        titleLabel.Text = "コンビニ収納バーコード";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // formatLabel
        //
        formatLabel.Location = new Point(297, 14);
        formatLabel.Name = "formatLabel";
        formatLabel.Size = new Size(130, 50);
        formatLabel.TabIndex = 4;
        formatLabel.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        formatLabel.ForeColor = Color.FromArgb(32, 84, 198);
        formatLabel.Text = "GS1-128";
        formatLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // resetButton
        //
        resetButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        resetButton.Location = new Point(738, 20);
        resetButton.Name = "resetButton";
        resetButton.Size = new Size(142, 36);
        resetButton.TabIndex = 5;
        resetButton.BackColor = Color.White;
        resetButton.Cursor = Cursors.Hand;
        resetButton.FlatAppearance.BorderColor = Color.FromArgb(187, 201, 222);
        resetButton.FlatAppearance.BorderSize = 1;
        resetButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 243, 255);
        resetButton.FlatStyle = FlatStyle.Flat;
        resetButton.Font = new Font("Yu Gothic UI", 10.5F, FontStyle.Bold);
        resetButton.ForeColor = Color.FromArgb(21, 39, 67);
        resetButton.Text = "サンプルに戻す";
        resetButton.UseVisualStyleBackColor = false;
        resetButton.Click += ResetButton_Click;
        //
        // feedbackLabel
        //
        feedbackLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        feedbackLabel.Location = new Point(22, 603);
        feedbackLabel.Name = "feedbackLabel";
        feedbackLabel.Size = new Size(527, 42);
        feedbackLabel.TabIndex = 6;
        feedbackLabel.Font = new Font("Yu Gothic UI", 10F);
        feedbackLabel.ForeColor = Color.FromArgb(82, 100, 126);
        feedbackLabel.Text = "";
        feedbackLabel.TextAlign = ContentAlignment.MiddleLeft;
        feedbackLabel.AutoEllipsis = true;
        //
        // copyButton
        //
        copyButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        copyButton.Location = new Point(572, 604);
        copyButton.Name = "copyButton";
        copyButton.Size = new Size(138, 42);
        copyButton.TabIndex = 7;
        copyButton.BackColor = Color.White;
        copyButton.Cursor = Cursors.Hand;
        copyButton.FlatAppearance.BorderColor = Color.FromArgb(187, 201, 222);
        copyButton.FlatAppearance.BorderSize = 1;
        copyButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(236, 243, 255);
        copyButton.FlatStyle = FlatStyle.Flat;
        copyButton.Font = new Font("Yu Gothic UI", 10.5F, FontStyle.Bold);
        copyButton.ForeColor = Color.FromArgb(21, 39, 67);
        copyButton.Text = "44桁をコピー";
        copyButton.UseVisualStyleBackColor = false;
        copyButton.Click += CopyButton_Click;
        //
        // saveButton
        //
        saveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        saveButton.Location = new Point(724, 604);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(156, 42);
        saveButton.TabIndex = 8;
        saveButton.BackColor = Color.FromArgb(32, 84, 198);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderColor = Color.FromArgb(32, 84, 198);
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 71, 173);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Yu Gothic UI", 10.5F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Text = "PNG を保存…";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += SaveButton_Click;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(241, 245, 251);
        ClientSize = new Size(904, 664);
        Font = new Font("Yu Gothic UI", 10F);
        ForeColor = Color.FromArgb(21, 39, 67);
        MinimumSize = new Size(520, 360);
        AutoScroll = true;
        AutoScrollMinSize = new Size(904, 664);
        Name = "MainForm";
        ShowIcon = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Barcode Tester";
        Controls.Add(workspace);
        metricsTable.ResumeLayout(false);
        fieldsTable.ResumeLayout(false);
        resolutions.ResumeLayout(false);
        outputCard.ResumeLayout(false);
        inputFrame.ResumeLayout(false);
        inputFrame.PerformLayout();
        inputCard.ResumeLayout(false);
        workspace.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private Panel workspace;
    private CardPanel inputCard;
    private CardPanel inputFrame;
    private TextBox digitsBox;
    private Label digitsTitle;
    private Label countLabel;
    private Button addButton;
    private Button clearButton;
    private Label checkLabel;
    private Label statusLabel;
    private CardPanel outputCard;
    private RadioButton previewTab;
    private RadioButton detailsTab;
    private Label dpiLabel;
    private Panel resolutions;
    private RadioButton dpi300;
    private RadioButton dpi400;
    private RadioButton dpi480;
    private RadioButton dpi600;
    private RadioButton dpi1200;
    private BarcodePreview preview;
    private TableLayoutPanel fieldsTable;
    private Label emptyLabel;
    private Panel separator;
    private TableLayoutPanel metricsTable;
    private Label pixelTitle;
    private Label pixelValue;
    private Label sizeTitle;
    private Label sizeValue;
    private Label moduleTitle;
    private Label moduleValue;
    private Label quietTitle;
    private Label quietValue;
    private BarcodeMark mark;
    private Label titleLabel;
    private Label formatLabel;
    private Button resetButton;
    private Label feedbackLabel;
    private Button copyButton;
    private Button saveButton;
}
