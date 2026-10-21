using Xunit;
using AspireKnowledgeBase.ApiService;
using System.IO;
using System.Threading.Tasks;

namespace AspireKnowledgeBase.Tests;

public class FileContextPluginTests
{
    [Fact]
    public void ReadFilesContext_ReturnsEmpty_WhenDirectoryDoesNotExist()
    {
        // Arrange
        var nonExistentPath = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var plugin = new FileContextPlugin(nonExistentPath);

        // Act
        var result = plugin.ReadFilesContext();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public void ReadFilesContext_ReturnsTextContent_WhenTxtFilesExist()
    {
        // Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var file1 = Path.Combine(tempDirectory, "file1.txt");
            var file2 = Path.Combine(tempDirectory, "file2.txt");

            File.WriteAllText(file1, "Contenido de archivo uno.");
            File.WriteAllText(file2, "Contenido de archivo dos.");

            var plugin = new FileContextPlugin(tempDirectory);

            // Act
            var result = plugin.ReadFilesContext();

            // Assert
            Assert.Contains("Contenido de archivo uno.", result);
            Assert.Contains("Contenido de archivo dos.", result);
        }
        finally
        {
            // Clean up
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ReadFilesContext_SeparatesEachFileWithNewLine()
    {
        // Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);

        try
        {
            File.WriteAllText(Path.Combine(tempDirectory, "a.txt"), "uno");
            File.WriteAllText(Path.Combine(tempDirectory, "b.txt"), "dos");

            var plugin = new FileContextPlugin(tempDirectory);

            // Act
            var lines = plugin.ReadFilesContext().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

            // Assert
            Assert.Equal(["dos", "uno"], lines.OrderBy(l => l));
        }
        finally
        {
            // Clean up
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ReadFilesContext_ExcludesFolderReadme_ButKeepsReadmesInSubfolders()
    {
        // Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        var subDirectory = Path.Combine(tempDirectory, "sub");
        Directory.CreateDirectory(subDirectory);

        try
        {
            File.WriteAllText(Path.Combine(tempDirectory, "README.txt"), "Explicación de la carpeta.");
            File.WriteAllText(Path.Combine(subDirectory, "readme.txt"), "Documento en subcarpeta.");
            File.WriteAllText(Path.Combine(tempDirectory, "doc.txt"), "Contenido real.");

            var plugin = new FileContextPlugin(tempDirectory);

            // Act
            var result = plugin.ReadFilesContext();

            // Assert
            Assert.DoesNotContain("Explicación de la carpeta.", result);
            Assert.Contains("Documento en subcarpeta.", result);
            Assert.Contains("Contenido real.", result);
        }
        finally
        {
            // Clean up
            Directory.Delete(tempDirectory, true);
        }
    }

    [Fact]
    public void ReadFilesContext_IgnoresOtherExtensions_WhenMixedFilesExist()
    {
        // Arrange
        var tempDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(tempDirectory);

        try
        {
            var txtFile = Path.Combine(tempDirectory, "valid.txt");
            var pngFile = Path.Combine(tempDirectory, "ignored.png");

            File.WriteAllText(txtFile, "Texto valido.");
            File.WriteAllText(pngFile, "Imagen binaria simulada.");

            var plugin = new FileContextPlugin(tempDirectory);

            // Act
            var result = plugin.ReadFilesContext();

            // Assert
            Assert.Contains("Texto valido.", result);
            Assert.DoesNotContain("Imagen binaria simulada.", result);
        }
        finally
        {
            // Clean up
            Directory.Delete(tempDirectory, true);
        }
    }
}
