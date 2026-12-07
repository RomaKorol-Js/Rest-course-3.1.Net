using Application.Common.Interfaces.Storage;

namespace Infrastructure.Storage;

public sealed class LocalFileStorage(string rootPath) : IFileStorage
{
    public async Task SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken)
    {
        var path = Path.Combine(rootPath, relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        await using var output = new FileStream(path, FileMode.Create);
        await content.CopyToAsync(output, cancellationToken);
    }
}
