using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

namespace RestroFront.Helpers
{
    public interface IRazorViewToStringRenderer
    {
        Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model);
    }

    /// <summary>
    /// Renders a Razor .cshtml view to a raw HTML string without going through
    /// an HTTP response. Used so the SAME view/template can be:
    ///   1) Returned directly for "Print HTML" (browser handles printing), and
    ///   2) Fed into DinkToPdf as HTML source for "Print PDF".
    /// One template, two outputs - no duplication.
    /// </summary>
    public class RazorViewToStringRenderer : IRazorViewToStringRenderer
    {
        private readonly IRazorViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IServiceProvider _serviceProvider;

        public RazorViewToStringRenderer(
            IRazorViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IServiceProvider serviceProvider)
        {
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _serviceProvider = serviceProvider;
        }

        public async Task<string> RenderViewToStringAsync<TModel>(string viewName, TModel model)
        {
            var httpContext = new DefaultHttpContext { RequestServices = _serviceProvider };
            var actionContext = new ActionContext(httpContext, new Microsoft.AspNetCore.Routing.RouteData(), new ActionDescriptor());

            await using var sw = new StringWriter();

            // GetView needs an absolute path ("/Views/.../X.cshtml" or "~/Views/.../X.cshtml")
            // and resolves it directly - no controller/RouteData context required.
            // FindView, by contrast, builds its search paths FROM RouteData's
            // "controller" value, which is empty here since this isn't a real
            // request - that's why FindView fails even when the file exists.
            var isAbsolutePath = viewName.StartsWith("~/") || viewName.StartsWith("/");

            var viewResult = isAbsolutePath
                ? _viewEngine.GetView(executingFilePath: null, viewPath: viewName, isMainPage: true)
                : _viewEngine.FindView(actionContext, viewName, isMainPage: true);

            if (!viewResult.Success)
            {
                var searched = string.Join(", ", viewResult.SearchedLocations ?? Array.Empty<string>());
                throw new InvalidOperationException(
                    $"Could not find view '{viewName}'. Searched locations: {searched}. " +
                    "Pass an absolute path like \"/Views/DayBooksReport/_PrintDayBook.cshtml\" to use GetView, " +
                    "or a plain name like \"_PrintDayBook\" to use FindView (requires controller RouteData).");
            }

            var viewDictionary = new ViewDataDictionary<TModel>(
                new EmptyModelMetadataProvider(),
                new ModelStateDictionary())
            {
                Model = model
            };

            var viewContext = new ViewContext(
                actionContext,
                viewResult.View,
                viewDictionary,
                new TempDataDictionary(actionContext.HttpContext, _tempDataProvider),
                sw,
                new HtmlHelperOptions());

            await viewResult.View.RenderAsync(viewContext);

            return sw.ToString();
        }
    }
}