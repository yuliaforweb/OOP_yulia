using System.IO.Compression;
using System.Security;
using System.Text;

namespace Lab13_DocxTable;

// Формує документ .docx (Office Open XML) із таблицею N x M без COM-інтеропу
public static class DocxBuilder
{
    public static string[,] MakeData(int rows, int cols, string mode)
    {
        var d = new string[rows + 1, cols];
        var rnd = new Random(43);
        for (int j = 0; j < cols; j++) d[0, j] = $"Стовпець {j + 1}";
        for (int i = 1; i <= rows; i++)
            for (int j = 0; j < cols; j++)
                d[i, j] = mode switch
                {
                    "Добуток індексів" => ((i) * (j + 1)).ToString(),
                    "Випадкові числа" => rnd.Next(10, 100).ToString(),
                    _ => $"Р{i}С{j + 1}"
                };
        return d;
    }

    private static string Esc(string s) => SecurityElement.Escape(s) ?? "";

    public static void Build(string path, string title, string[,] data)
    {
        int rows = data.GetLength(0), cols = data.GetLength(1);
        bool landscape = cols > 7;
        int pageW = landscape ? 16838 : 11906, pageH = landscape ? 11906 : 16838;
        int usable = pageW - 2 * 1134;
        int colW = usable / cols;

        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
        sb.Append("<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>");
        // заголовок: по центру, жирний, 16 пт
        sb.Append("<w:p><w:pPr><w:jc w:val=\"center\"/><w:spacing w:after=\"240\"/></w:pPr><w:r><w:rPr><w:b/><w:sz w:val=\"32\"/></w:rPr>")
          .Append($"<w:t>{Esc(title)}</w:t></w:r></w:p>");
        sb.Append("<w:tbl><w:tblPr><w:tblW w:w=\"0\" w:type=\"auto\"/><w:jc w:val=\"center\"/><w:tblBorders>");
        foreach (var side in new[] { "top", "left", "bottom", "right", "insideH", "insideV" })
            sb.Append($"<w:{side} w:val=\"single\" w:sz=\"6\" w:space=\"0\" w:color=\"000000\"/>");
        sb.Append("</w:tblBorders></w:tblPr><w:tblGrid>");
        for (int j = 0; j < cols; j++) sb.Append($"<w:gridCol w:w=\"{colW}\"/>");
        sb.Append("</w:tblGrid>");
        for (int i = 0; i < rows; i++)
        {
            sb.Append("<w:tr>");
            for (int j = 0; j < cols; j++)
            {
                sb.Append($"<w:tc><w:tcPr><w:tcW w:w=\"{colW}\" w:type=\"dxa\"/>");
                if (i == 0) sb.Append("<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"D9E2F3\"/>");
                sb.Append("<w:vAlign w:val=\"center\"/></w:tcPr><w:p><w:pPr><w:jc w:val=\"center\"/></w:pPr><w:r>");
                if (i == 0) sb.Append("<w:rPr><w:b/></w:rPr>");
                sb.Append($"<w:t>{Esc(data[i, j])}</w:t></w:r></w:p></w:tc>");
            }
            sb.Append("</w:tr>");
        }
        sb.Append("</w:tbl>");
        sb.Append($"<w:p><w:pPr><w:spacing w:before=\"240\"/></w:pPr><w:r><w:rPr><w:i/></w:rPr><w:t>Таблицю створено автоматично: {rows - 1} рядків, {cols} стовпців.</w:t></w:r></w:p>");
        sb.Append($"<w:sectPr><w:pgSz w:w=\"{pageW}\" w:h=\"{pageH}\"{(landscape ? " w:orient=\"landscape\"" : "")}/><w:pgMar w:top=\"1134\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1134\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/></w:sectPr>");
        sb.Append("</w:body></w:document>");

        if (File.Exists(path)) File.Delete(path);
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        void Add(string name, string content)
        {
            var e = zip.CreateEntry(name);
            using var w = new StreamWriter(e.Open(), new UTF8Encoding(false));
            w.Write(content);
        }
        Add("[Content_Types].xml", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
        Add("_rels/.rels", "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
        Add("word/document.xml", sb.ToString());
    }

    // Під Wine відкриваємо файл у LibreOffice Writer на хості (звичайний Word тут недоступний)
    public static bool OpenInWriter(string windowsPath, out string how)
    {
        string unix = windowsPath.StartsWith("Z:") ? windowsPath.Substring(2).Replace('\\', '/') : windowsPath;
        try
        {
            // необов'язковий окремий профіль LibreOffice (змінна середовища LO_PROFILE) - для автоматичної зйомки
            string profile = Environment.GetEnvironmentVariable("LO_PROFILE") is { Length: > 0 } p ? $"-env:UserInstallation=file://{p} " : "";
            var psi = new System.Diagnostics.ProcessStartInfo("cmd.exe", $"/c start /unix /usr/bin/flatpak-spawn --host /usr/bin/soffice {profile}--writer \"{unix}\"")
            { UseShellExecute = false, CreateNoWindow = true };
            System.Diagnostics.Process.Start(psi);
            how = "LibreOffice Writer";
            return true;
        }
        catch (Exception ex) { how = ex.Message; return false; }
    }
}
