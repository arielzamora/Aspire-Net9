using System.Text;
using UglyToad.PdfPig;

namespace AspireKnowledgeBase.ApiService;

public class FileContextPlugin
{
    // Archivo que documenta la carpeta de conocimiento; no es contenido para el modelo.
    public const string FolderReadmeFileName = "readme.txt";

    private readonly string _directoryPath;

    public FileContextPlugin(string directoryPath)
    {
        _directoryPath = directoryPath;
    }

    /// <summary>Reads the content of local PDF and TXT files to use as knowledge base context.</summary>
    public string ReadFilesContext()
    {
        var context = new StringBuilder();

        if (Directory.Exists(_directoryPath))
        {
            var files = Directory.GetFiles(_directoryPath, "*.*", SearchOption.AllDirectories)
                                 .Where(f => f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                                             f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                                 .Where(f => !IsFolderReadme(f));

            foreach (var file in files)
            {
                if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    context.AppendLine(File.ReadAllText(file));
                }
                else if (file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    using var document = PdfDocument.Open(file);
                    foreach (var page in document.GetPages())
                    {
                        context.AppendLine(page.Text);
                    }
                }
            }
        }
        return context.ToString();
    }

    private bool IsFolderReadme(string file) =>
        string.Equals(Path.GetFullPath(file), Path.GetFullPath(Path.Combine(_directoryPath, FolderReadmeFileName)),
                      StringComparison.OrdinalIgnoreCase);
}
