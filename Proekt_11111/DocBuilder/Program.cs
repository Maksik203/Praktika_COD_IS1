using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

var baseDir = AppContext.BaseDirectory;
var solutionRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
var projectRoot = Path.Combine(solutionRoot, "LibraryApp");
var markdownPath = Path.GetFullPath(Path.Combine(projectRoot, "Docs", "UserGuide.md"));
var docxPath = Path.GetFullPath(Path.Combine(projectRoot, "Docs", "UserGuide.docx"));

if (!File.Exists(markdownPath))
{
    Console.WriteLine($"Markdown file not found: {markdownPath}");
    return;
}

var lines = File.ReadAllLines(markdownPath);

using var document = WordprocessingDocument.Create(docxPath, WordprocessingDocumentType.Document);
var mainPart = document.AddMainDocumentPart();
mainPart.Document = new Document(new Body());
var body = mainPart.Document.Body!;

foreach (var line in lines)
{
    if (string.IsNullOrWhiteSpace(line))
    {
        body.AppendChild(new Paragraph(new Run(new Text(string.Empty))));
        continue;
    }

    if (line.StartsWith("#"))
    {
        var text = line.Trim('#', ' ');
        var heading = new Paragraph(
            new ParagraphProperties(new ParagraphStyleId { Val = "Heading1" }),
            new Run(new Text(text)));
        body.AppendChild(heading);
        continue;
    }

    if (line.StartsWith("- "))
    {
        var item = new Paragraph(
            new ParagraphProperties(
                new NumberingProperties(
                    new NumberingLevelReference { Val = 0 },
                    new NumberingId { Val = 1 })),
            new Run(new Text(line.Substring(2))));
        body.AppendChild(item);
        continue;
    }

    body.AppendChild(new Paragraph(new Run(new Text(line))));
}

AddNumberingPart(mainPart);
Console.WriteLine($"Document generated: {docxPath}");

static void AddNumberingPart(MainDocumentPart mainPart)
{
    if (mainPart.NumberingDefinitionsPart != null)
    {
        return;
    }

    var numberingPart = mainPart.AddNewPart<NumberingDefinitionsPart>();
    numberingPart.Numbering = new Numbering(
        new AbstractNum(
            new Level(
                new NumberingFormat { Val = NumberFormatValues.Bullet },
                new LevelText { Val = "•" },
                new ParagraphProperties(new Indentation { Left = "720", Hanging = "360" }))
            { LevelIndex = 0 })
        { AbstractNumberId = 1 },
        new NumberingInstance(
            new AbstractNumId { Val = 1 })
        { NumberID = 1 });
}
