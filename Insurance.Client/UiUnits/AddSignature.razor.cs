using Insurance.Client.Contracts.Reponses;
using Insurance.Client.Contracts.Requests;
using Insurance.Client.Http;
using Microsoft.JSInterop;

namespace Insurance.Client.UiUnits;

public sealed partial class AddSignature
{
    [Inject] private IDocumentRestService _documentRestService { get; set; }
    [Inject] private IJSRuntime _jsRuntime { get; set; }

    [Parameter] public string AccountId { get; set; }
    [Parameter] public EventCallback<string> OnSignComplete { get; set; }

    private SignatureRequest Request { get; set; } = new();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && string.IsNullOrWhiteSpace(Request.Signature))
        {
            try
            {
                await _jsRuntime.InvokeVoidAsync("initSignature");
            }
            catch (Exception e)
            {

            }
            finally
            {

            }
        }
    }

    private async Task RenderCanvas()
    {
        try
        {
            await _jsRuntime.InvokeVoidAsync("initSignature");
        }
        catch (Exception e)
        {

        }
        finally
        {

        }
    }

    private async Task ClearPadAsync()
    {
        await _jsRuntime.InvokeVoidAsync("clearSignaturePad");
    }

    private async Task SaveSignature()
    {
        try
        {
            LoadingHandler.StartLoading();

            SignatureRequest request = new()
            {
                AccountId = AccountId,
                Signature = await _jsRuntime.InvokeAsync<string>("saveSignature"),
                SignatureContentType = "data/png",
                Height = 150,
                Width = 400
            };

            var response = await _documentRestService.SaveSignatureAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                return;
            }

            Request.Signature = request.Signature;
            Request.SignatureContentType = "data/png";
            Request.Height = 150;
            Request.Width = 400;

            await OnSignComplete.InvokeAsync(request.Signature);
        }
        catch (Exception e)
        {

        }
        finally
        {
            LoadingHandler.StopLoading();
        }
    }

}