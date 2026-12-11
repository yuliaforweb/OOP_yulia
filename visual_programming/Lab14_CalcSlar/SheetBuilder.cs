using System.IO.Compression;
using System.Security;
using System.Text;

namespace Lab14_CalcSlar;

// Формує книгу .xlsx (SpreadsheetML) із матрицями та формулами MDETERM, MINVERSE, MMULT.
// Значення формул у файл не записуються: їх обчислює табличний процесор під час відкриття.
public static class SheetBuilder
{
    private static string Esc(string s) => SecurityElement.Escape(s) ?? "";
    private static string Num(double v) => v.ToString("R", System.Globalization.CultureInfo.InvariantCulture);

    public static void Build(string path, double[,] a, double[] b, string title)
    {
        int n = b.Length;
        var cells = new SortedDictionary<int, SortedDictionary<int, string>>();
        void Put(int row, int col, string xml) { if (!cells.ContainsKey(row)) cells[row] = new(); cells[row][col] = xml; }
        string R(int row, int col) => $"{(char)('A' + col)}{row}";
        void Text(int row, int col, string t, int style = 0) => Put(row, col, $"<c r=\"{R(row, col)}\" s=\"{style}\" t=\"inlineStr\"><is><t>{Esc(t)}</t></is></c>");
        void Number(int row, int col, double v) => Put(row, col, $"<c r=\"{R(row, col)}\" s=\"3\"><v>{Num(v)}</v></c>");
        void Formula(int row, int col, string f) => Put(row, col, $"<c r=\"{R(row, col)}\" s=\"2\"><f>{Esc(f)}</f></c>");
        void ArrayFormula(int row, int col, int h, int w, string f)
        {
            Put(row, col, $"<c r=\"{R(row, col)}\" s=\"2\"><f t=\"array\" ref=\"{R(row, col)}:{R(row + h - 1, col + w - 1)}\">{Esc(f)}</f></c>");
            for (int i = 0; i < h; i++) for (int j = 0; j < w; j++) if (i + j > 0) Put(row + i, col + j, $"<c r=\"{R(row + i, col + j)}\" s=\"2\"/>");
        }

        int top = 4;                                    // перший рядок матриці A
        int last = top + n - 1;
        string rngA = $"A{top}:{(char)('A' + n - 1)}{last}", rngB = $"{(char)('A' + n + 1)}{top}:{(char)('A' + n + 1)}{last}";
        Text(1, 0, title, 1);
        Text(3, 0, "Матриця коефіцієнтів A", 1); Text(3, n + 1, "Вектор B", 1);
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++) Number(top + i, j, a[i, j]);
            Number(top + i, n + 1, b[i]);
        }
        int r = last + 2;
        Text(r, 0, "Визначник det(A) = MDETERM(A)", 1);
        Formula(r, n + 1, $"MDETERM({rngA})");
        r += 2;
        Text(r, 0, "Обернена матриця A^-1 = MINVERSE(A)", 1);
        int invTop = r + 1;
        ArrayFormula(invTop, 0, n, n, $"MINVERSE({rngA})");
        string rngInv = $"A{invTop}:{(char)('A' + n - 1)}{invTop + n - 1}";
        r = invTop + n + 1;
        Text(r, 0, "Розв'язок X = A^-1 * B = MMULT(A^-1, B)", 1);
        int xTop = r + 1;
        for (int i = 0; i < n; i++) Text(xTop + i, 0, $"x{i + 1} =", 1);
        ArrayFormula(xTop, 1, n, 1, $"MMULT({rngInv},{rngB})");
        r = xTop + n + 1;
        Text(r, 0, "Перевірка A * X (має дорівнювати B)", 1);
        int cTop = r + 1;
        ArrayFormula(cTop, 1, n, 1, $"MMULT({rngA},B{xTop}:B{xTop + n - 1})");

        var sheet = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><cols><col min=\"1\" max=\"6\" width=\"16\" customWidth=\"1\"/></cols><sheetData>");
        foreach (var row in cells)
        {
            sheet.Append($"<row r=\"{row.Key}\">");
            foreach (var c in row.Value) sheet.Append(c.Value);
            sheet.Append("</row>");
        }
        sheet.Append("</sheetData></worksheet>");

        const string styles = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            "<numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"0.0000\"/></numFmts>" +
            "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
            "<fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFE2EFDA\"/></patternFill></fill></fills>" +
            "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border><left style=\"thin\"/><right style=\"thin\"/><top style=\"thin\"/><bottom style=\"thin\"/><diagonal/></border></borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs>" +
            "<cellXfs count=\"4\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
            "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\"/></cellXfs></styleSheet>";

        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        void Add(string name, string content)
        {
            var e = zip.CreateEntry(name);
            using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
            w.Write(content);
        }
        Add("[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
        Add("_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
        Add("xl/workbook.xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"СЛАР\" sheetId=\"1\" r:id=\"rId1\"/></sheets><calcPr fullCalcOnLoad=\"1\"/></workbook>");
        Add("xl/_rels/workbook.xml.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
        Add("xl/styles.xml", styles);
        Add("xl/worksheets/sheet1.xml", sheet.ToString());
    }

    // відкриває файл у LibreOffice Calc на хості (Excel під Wine недоступний)
    public static bool OpenInCalc(string windowsPath, out string how)
    {
        string unix = windowsPath.StartsWith("Z:") ? windowsPath.Substring(2).Replace('\\', '/') : windowsPath;
        try
        {
            string profile = Environment.GetEnvironmentVariable("LO_PROFILE") is { Length: > 0 } p ? $"-env:UserInstallation=file://{p} " : "";
            var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c start /unix /usr/bin/flatpak-spawn --host /usr/bin/soffice {profile}--calc \"{unix}\"")
            { UseShellExecute = false, CreateNoWindow = true };
            System.Diagnostics.Process.Start(psi);
            how = "LibreOffice Calc";
            return true;
        }
        catch (Exception ex) { how = ex.Message; return false; }
    }
}
