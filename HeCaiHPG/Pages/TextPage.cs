using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using HeCaiHPG.Services;

namespace HeCaiHPG.Pages;

public class TextPage : ContentPage
{
	private readonly HpgItem _item;
	private readonly Editor _editor;

	public TextPage(HpgItem item)
	{
		_item = item;
		Title = item.Name;
		BackgroundColor = Color.FromArgb("#FBF8F1");

		Label info = new Label
		{
			Text = "大小 " + item.Size + " 字节 · " + item.Group,
			FontSize = 11,
			TextColor = Color.FromArgb("#9A8F80"),
			Margin = new Thickness(12, 8, 12, 4)
		};

		_editor = new Editor
		{
			IsReadOnly = true,
			FontSize = 13,
			BackgroundColor = Colors.White,
			TextColor = Color.FromArgb("#2E2622"),
			Margin = new Thickness(8, 0, 8, 8)
		};

		Grid grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		grid.Add(info, 0, 0);
		grid.Add(_editor, 0, 1);
		Content = grid;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (string.IsNullOrEmpty(_editor.Text))
		{
			string text = await HpgData.ReadTextAsync(_item);
			_editor.Text = text;
		}
	}
}
