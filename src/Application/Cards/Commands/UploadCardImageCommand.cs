//using Domain.Cards;
//using MediatR;
//using Domain.Cards;

//namespace Application.Cards.Commands;

//public record UploadCardImageCommand : IRequest<CardImage>
//{
//    public required Stream FileStream { get; init; }
//}

//public class UploadCardImageCommandHandler : IRequestHandler<UploadCardImageCommand, CardImage>
//{
//    public async Task<CardImage> Handle(UploadCardImageCommand request, CancellationToken cancellationToken)
//    {
//        var imageId = CardImageId.New();
//        var image = CardImage.New(imageId, imageId.ToString());
//        var directory = Path.GetDirectoryName(image.FilePath)!;
//        Directory.CreateDirectory(directory);

//        await using var output = new FileStream(image.FilePath, FileMode.CreateNew, FileAccess.Write);
//        await request.FileStream.CopyToAsync(output, cancellationToken);
//        return image;
//    }
//}