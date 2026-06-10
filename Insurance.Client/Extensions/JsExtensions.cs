using Microsoft.JSInterop;

namespace Insurance.Client.Extensions;

public static class JsExtensions
{
    public static ValueTask GenerateFile(this IJSRuntime jSRuntime, string fileName, string fileBytes, string contentType)
            => jSRuntime.InvokeVoidAsync("generateFile", fileName, fileBytes, contentType);
}
