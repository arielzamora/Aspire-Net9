using Microsoft.SemanticKernel;
using System.ComponentModel;
using UglyToad.PdfPig;

namespace AspireKnowledgeBase.ApiService;

public class FileContextPlugin
{
    private readonly string _directoryPath;

    public FileContextPlugin(string directoryPath)
    {
        _directoryPath = directoryPath;
    }

    [KernelFunction, Description("Reads the content of local PDF and TXT files to use as knowledge base context.")]
    public string ReadFilesContext()
    {
        var context = string.Empty;

        if (Directory.Exists(_directoryPath))
        {
            var files = Directory.GetFiles(_directoryPath, "*.*", SearchOption.AllDirectories)
                                 .Where(f => f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) || 
                                             f.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase));
                                 
            foreach (var file in files)
            {
                if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    context += File.ReadAllText(file) + "\n";
                }
                else if (file.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                {
                    using var document = PdfDocument.Open(file);
                    foreach (var page in document.GetPages())
                    {
                        context += page.Text + "\n";
                    }
                }
            }
        }
        return context;
    }
}
