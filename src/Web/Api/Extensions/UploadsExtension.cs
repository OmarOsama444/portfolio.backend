using Infrastructure.Services;
using Microsoft.Extensions.FileProviders;

namespace Api.Extensions;

public static class UploadsExtension
{
    public static IApplicationBuilder UseUploads(this WebApplication app)
    {
        var folder = ActivatorUtilities.CreateInstance<LocalFileService>(app.Services).Folder;
        Directory.CreateDirectory(folder);
        return app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(folder),
            RequestPath = LocalFileService.UrlPrefix.TrimEnd('/'),
            OnPrepareResponse = ctx => ctx.Context.Response.Headers.XContentTypeOptions = "nosniff",
        });
    }
}
