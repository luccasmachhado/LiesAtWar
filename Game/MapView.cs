using Godot;
using LiesAtWar.Models.Map.CountryPalettes;
using LiesAtWar.Models.Map.MapGenerators;
using LiesAtWar.Models.Map.Provinces;
using LiesAtWar.Models.Map.WorldMaps;
using LiesAtWar.Scenarios.PreWar;

public partial class MapView : Node2D
{
	private WorldMap _map;
	private ImageTexture _texture;
	private Camera2D _camera;
	private System.Collections.Generic.Dictionary<string, (byte R, byte G, byte B)> _colors;

	public override void _Ready()
	{
		var json = FileAccess.GetFileAsString("res://data/europe.geojson");
		_map = MapGenerator.GenerateFromJson(json);
		PreWarScenario.Load(_map);
		// Calculadas uma vez: o país mantém a cor mesmo quando o território muda.
		_colors = CountryPalette.Build(_map);

		_texture = ImageTexture.CreateFromImage(BuildImage());
		AddChild(new Sprite2D
		{
			Texture = _texture,
			Centered = false,
			TextureFilter = TextureFilterEnum.Nearest
		});

		_camera = new Camera2D { Position = new Vector2(_map.Width, _map.Height) / 2 };
		AddChild(_camera);
	}

	// Chame depois de mudar o dono de províncias.
	public void Refresh() => _texture.Update(BuildImage());

	private Image BuildImage()
	{
		var pixels = new byte[_map.Width * _map.Height * 3];

		foreach (var province in _map.Provinces)
		{
			var color = ColorOf(province);
			int i = ((_map.Height - 1 - province.Y) * _map.Width + province.X) * 3;
			pixels[i] = (byte)color.R8;
			pixels[i + 1] = (byte)color.G8;
			pixels[i + 2] = (byte)color.B8;
		}

		return Image.CreateFromData(_map.Width, _map.Height, false, Image.Format.Rgb8, pixels);
	}

	private Color ColorOf(Province province)
	{
		if (!province.IsLand) return Color.Color8(64, 105, 150);

		var tag = CountryPalette.TagOf(province);
		if (tag == null || !_colors.TryGetValue(tag, out var rgb)) return Color.Color8(190, 190, 180);

		var color = Color.Color8(rgb.R, rgb.G, rgb.B);
		return IsBorder(province, tag) ? color.Darkened(0.7f) : color;
	}

	// Fronteira: o vizinho a leste ou ao norte é de outro país.
	private bool IsBorder(Province province, string tag)
	{
		var east = CountryPalette.TagOf(_map.Get(province.X + 1, province.Y));
		var north = CountryPalette.TagOf(_map.Get(province.X, province.Y + 1));
		return (east != null && east != tag) || (north != null && north != tag);
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is not InputEventMouseButton { Pressed: true } click) return;

		if (click.ButtonIndex == MouseButton.WheelUp) _camera.Zoom *= 1.2f;
		if (click.ButtonIndex == MouseButton.WheelDown) _camera.Zoom /= 1.2f;

		if (click.ButtonIndex == MouseButton.Left)
		{
			var mouse = GetLocalMousePosition();
			var province = _map.Get(Mathf.FloorToInt(mouse.X),
				_map.Height - 1 - Mathf.FloorToInt(mouse.Y));
			GD.Print(province?.Owner?.Name ?? "sem dono");
		}
	}
}
