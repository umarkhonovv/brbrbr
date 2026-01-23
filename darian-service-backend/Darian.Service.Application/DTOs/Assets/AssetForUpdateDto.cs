using System.ComponentModel;

namespace Darian.Service.Application.DTOs.Assets;

public class AssetForUpdateDto
{
    [DefaultValue(null)]
    public string Title { get; set; }

    [DefaultValue(null)]
    public string Version { get; set; }

    [DefaultValue(null)]
    public bool? IsRequired { get; set; }
}
