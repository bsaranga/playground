using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.RazorPages;

public static class AllowListExtensions
{
    public static WebApplication UseAllowList(this WebApplication builder)
    {
        var allowedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var actionDescriptors = builder.Services.GetRequiredService<IActionDescriptorCollectionProvider>();
        foreach (var action in actionDescriptors.ActionDescriptors.Items.OfType<PageActionDescriptor>())
        {
            var template = action.AttributeRouteInfo?.Template;
            if (template is null)
            {
                allowedPaths.Add(action.ViewEnginePath);
                continue;
            }

            allowedPaths.Add("/" + template.Trim('/'));
        }

        var webRoot = builder.Environment.WebRootPath;
        if (!string.IsNullOrEmpty(webRoot) && Directory.Exists(webRoot))
        {
            foreach (var file in Directory.EnumerateFiles(webRoot, "*", SearchOption.AllDirectories))
            {
                var relative = Path.GetRelativePath(webRoot, file).Replace('\\', '/');
                allowedPaths.Add("/" + relative);
            }
        }

        builder.Use(async (context, next) =>
        {
            var path = context.Request.Path.Value ?? "/";
            if (path.Length > 1 && path.EndsWith('/'))
                path = path.TrimEnd('/');

            if (!allowedPaths.Contains(path))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            await next();
        });

        return builder;
    }
}
