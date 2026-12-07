namespace Application.Common.Interfaces.Storage;

public interface IFileStorage
{
    Task SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken);
}
