using System.Text.Json;
using Iom.Core;
using Microsoft.JSInterop;

namespace Iom.Web;

public class PlayerStore(IJSRuntime js)
{
    private const string Key = "iom.player";
    public PlayerSettings Data { get; private set; } = new();
    public bool HasProfile { get; private set; }
    public double MorphPercent { get; set; }
    public double GoldPercent { get; set; }
    public double? MorphChance => Data.UseImport ? MorphPercent / 100 : null;
    public double? GoldChance => Data.UseImport ? GoldPercent / 100 : null;
    public int VeinId { get; set; } = 1;
    public bool IncludeVeinWorldFour { get; set; }
    public CardSettings Cards { get; set; } = new();
    public int FishingDock { get; set; }
    public int OreId { get; set; } = 1;
    public bool IncludeWorldFour { get; set; }
    public string? Warning { get; private set; }
    public event Action? Changed;
    private bool _protect;

    public async Task Load()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
            if (json != null)
            {
                Data = PlayerSettings.Restore(json);
                HasProfile = true;
            }
        }
        catch (Exception ex) when (ex is JSException or JsonException)
        {
            _protect = true;
            Warning = "Saved stats could not be read. Changes stay in memory until you reset storage.";
        }
    }

    public async Task Save(PlayerSettings data)
    {
        if (!ReferenceEquals(Data.Imported, data.Imported) || Data.UseImport != data.UseImport)
        {
            MorphPercent = GoldPercent = 0;
            Cards = new();
        }
        Data = data;
        HasProfile = true;
        if (!_protect)
        {
            try
            {
                await js.InvokeVoidAsync("localStorage.setItem", Key, data.Encode());
                Warning = null;
            }
            catch (JSException)
            {
                Warning = "Storage unavailable. Changes last only until reload.";
            }
        }

        Changed?.Invoke();
    }

    public async Task<bool> Reset()
    {
        try
        {
            await js.InvokeVoidAsync("localStorage.removeItem", Key);
            Data = new();
            HasProfile = false;
            MorphPercent = GoldPercent = 0;
            Cards = new();
            FishingDock = 0;
            VeinId = 1;
            IncludeVeinWorldFour = false;
            OreId = 1;
            IncludeWorldFour = false;
            _protect = false;
            Warning = null;
            Changed?.Invoke();
            return true;
        }
        catch (JSException)
        {
            Warning = "Could not remove saved stats. Check your browser storage permissions.";
            Changed?.Invoke();
            return false;
        }
    }
}
