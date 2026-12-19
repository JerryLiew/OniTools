using System.Collections.ObjectModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using OniTools.Data;
using OniTools.Models;

namespace OniTools.Services;

/// <summary>
/// 全局可配置的缺氧物质库服务：
/// - 持久化到可手动编辑的 data/elements.json
/// - 支持界面增/删/改、重置默认库、以及导入游戏原生 StreamingAssets/elements/*.yaml 或外部 JSON
/// - 物质数据库页面与热量计算器实时共享同一份动态集合
/// </summary>
public sealed class ElementCatalogService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public static ElementCatalogService Instance { get; } = new();

    public string ConfigFilePath { get; }

    public ObservableCollection<OniElement> Elements { get; } = [];

    public event EventHandler? CatalogChanged;

    public ElementCatalogService(string? customConfigPath = null)
    {
        ConfigFilePath = customConfigPath
            ?? Path.Combine(AppContext.BaseDirectory, "data", "elements.json");

        LoadOrInitialize();
    }

    public void LoadOrInitialize()
    {
        List<OniElement>? loaded = null;

        if (File.Exists(ConfigFilePath))
        {
            try
            {
                var json = File.ReadAllText(ConfigFilePath);
                loaded = JsonSerializer.Deserialize<List<OniElement>>(json, JsonOptions);
            }
            catch
            {
                loaded = null;
            }
        }

        if (loaded is null || loaded.Count == 0)
        {
            loaded = [.. OniElementRepository.DefaultElements];
            SaveInternal(loaded);
        }

        ReplaceCollection(loaded);
    }

    public void Save()
    {
        SaveInternal(Elements);
    }

    public void UpsertElement(OniElement element)
    {
        var idx = -1;
        for (var i = 0; i < Elements.Count; i++)
        {
            if (string.Equals(Elements[i].Id, element.Id, StringComparison.OrdinalIgnoreCase))
            {
                idx = i;
                break;
            }
        }

        if (idx >= 0)
        {
            Elements[idx] = element;
        }
        else
        {
            Elements.Insert(0, element);
        }

        Save();
        CatalogChanged?.Invoke(this, EventArgs.Empty);
    }

    public bool DeleteElement(string id)
    {
        var existing = Elements.FirstOrDefault(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase));
        if (existing is null)
        {
            return false;
        }

        Elements.Remove(existing);
        Save();
        CatalogChanged?.Invoke(this, EventArgs.Empty);
        return true;
    }

    public int MergeElements(IEnumerable<OniElement> incoming)
    {
        var map = Elements.ToDictionary(e => e.Id, StringComparer.OrdinalIgnoreCase);
        var count = 0;

        foreach (var item in incoming)
        {
            map[item.Id] = item;
            count++;
        }

        var merged = map.Values
            .OrderBy(e => e.State)
            .ThenByDescending(e => e.ThermalConductivity)
            .ToList();

        ReplaceCollection(merged);
        Save();
        return count;
    }

    public int ImportFromFiles(IEnumerable<string> filePaths)
    {
        var imported = new List<OniElement>();

        foreach (var path in filePaths)
        {
            if (!File.Exists(path))
            {
                continue;
            }

            var ext = Path.GetExtension(path).ToLowerInvariant();
            var content = File.ReadAllText(path);

            if (ext is ".yaml" or ".yml")
            {
                var fileName = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                ElementState? hint = fileName switch
                {
                    "solid" => ElementState.Solid,
                    "liquid" => ElementState.Liquid,
                    "gas" => ElementState.Gas,
                    _ => null
                };
                imported.AddRange(OniYamlElementImporter.ParseYaml(content, hint));
            }
            else if (ext == ".json")
            {
                var parsed = JsonSerializer.Deserialize<List<OniElement>>(content, JsonOptions);
                if (parsed is not null)
                {
                    imported.AddRange(parsed);
                }
            }
        }

        return imported.Count > 0 ? MergeElements(imported) : 0;
    }

    public void ResetToDefaults()
    {
        ReplaceCollection(OniElementRepository.DefaultElements);
        Save();
    }

    public OniElement GetByIdOrFirst(string id) =>
        Elements.FirstOrDefault(e => string.Equals(e.Id, id, StringComparison.OrdinalIgnoreCase))
        ?? Elements.First();

    public OniElement? FindByNameOrId(string token)
    {
        var trimmed = token.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return Elements.FirstOrDefault(e =>
            string.Equals(e.Name, trimmed, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.Id, trimmed, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(e.EnglishName, trimmed, StringComparison.OrdinalIgnoreCase))
            ?? Elements.FirstOrDefault(e =>
                e.Name.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                e.EnglishName.Contains(trimmed, StringComparison.OrdinalIgnoreCase));
    }

    public IReadOnlyList<(string Tag, int Count)> GetAllTagCounts() =>
        Elements
            .SelectMany(e => e.Tags)
            .GroupBy(t => t)
            .Select(g => (Tag: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Tag, StringComparer.CurrentCulture)
            .ToList();

    private void ReplaceCollection(IEnumerable<OniElement> items)
    {
        Elements.Clear();
        foreach (var item in items)
        {
            Elements.Add(item);
        }
        CatalogChanged?.Invoke(this, EventArgs.Empty);
    }

    private void SaveInternal(IEnumerable<OniElement> items)
    {
        try
        {
            var dir = Path.GetDirectoryName(ConfigFilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonSerializer.Serialize(items, JsonOptions);
            File.WriteAllText(ConfigFilePath, json);
        }
        catch
        {
            // 测试或只读目录下忽略磁盘写入错误
        }
    }
}
