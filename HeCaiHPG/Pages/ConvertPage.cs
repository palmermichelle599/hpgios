using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using HeCaiHPG.Services;

namespace HeCaiHPG.Pages;

public class ConvertPage : ContentPage
{
	private readonly Picker _picker = new Picker { Title = "选择属性" };
	private readonly Entry _numInput = new Entry { Placeholder = "输入号码，如 01,13,37（也可写 1,13,37）" };
	private readonly Entry _attrInput = new Entry { Placeholder = "输入属性值，如 鼠,牛,虎" };
	private readonly Label _numResult = new Label { FontSize = 15, TextColor = Color.FromArgb("#B71C1C") };
	private readonly Label _attrResult = new Label { FontSize = 15, TextColor = Color.FromArgb("#1A5E20") };
	private List<AttrDef> _defs = new List<AttrDef>();

	public ConvertPage()
	{
		Title = "属性转换";
		BackgroundColor = Color.FromArgb("#F6F2EA");

		Button toAttr = new Button { Text = "号码 → 属性", HeightRequest = 44, BackgroundColor = Color.FromArgb("#B71C1C"), TextColor = Colors.White, CornerRadius = 10 };
		toAttr.Clicked += delegate { DoNumbersToAttr(); };
		Button toNum = new Button { Text = "属性 → 号码", HeightRequest = 44, BackgroundColor = Color.FromArgb("#1A5E20"), TextColor = Colors.White, CornerRadius = 10 };
		toNum.Clicked += delegate { DoAttrToNumbers(); };

		VerticalStackLayout stack = new VerticalStackLayout
		{
			Spacing = 10,
			Padding = new Thickness(18, 12)
		};
		stack.Children.Add(_picker);
		stack.Children.Add(new Label { Text = "号码 → 属性", FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#3A2E2A") });
		stack.Children.Add(_numInput);
		stack.Children.Add(toAttr);
		stack.Children.Add(_numResult);
		stack.Children.Add(new Label { Text = "属性 → 号码", FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#3A2E2A"), Margin = new Thickness(0, 12, 0, 0) });
		stack.Children.Add(_attrInput);
		stack.Children.Add(toNum);
		stack.Children.Add(_attrResult);

		Content = new ScrollView { Content = stack };
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_defs.Count == 0)
		{
			_defs = (await AttrTable.GetAsync()).Where((AttrDef d) => d.Mapping.Count >= 49).ToList();
			foreach (AttrDef d in _defs)
			{
				_picker.Items.Add(d.Name + "（模" + d.Mod + "）");
			}
			if (_picker.Items.Count > 0)
			{
				_picker.SelectedIndex = 0;
			}
		}
	}

	private AttrDef Current => (_defs.Count == 0 || _picker.SelectedIndex < 0) ? null : _defs[_picker.SelectedIndex];

	private void DoNumbersToAttr()
	{
		AttrDef def = Current;
		if (def == null) { _numResult.Text = "请先选择属性"; return; }
		List<int> nums = _numInput.Text.Split(new[] { ',', '，', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
			.Select((string s) => int.TryParse(s.Trim(), out int v) ? v : -1)
			.Where((int v) => v >= 1 && v <= 49)
			.ToList();
		if (nums.Count == 0) { _numResult.Text = "没有识别到 1~49 的号码"; return; }
		_numResult.Text = string.Join("，", nums.Select((int n) => n.ToString("D2") + "=" + def.ValueOf(n)));
	}

	private void DoAttrToNumbers()
	{
		AttrDef def = Current;
		if (def == null) { _attrResult.Text = "请先选择属性"; return; }
		string[] attrs = _attrInput.Text.Split(new[] { ',', '，', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		if (attrs.Length == 0) { _attrResult.Text = "请输入属性值"; return; }
		List<string> parts = new List<string>();
		foreach (string a in attrs)
		{
			List<int> ns = def.NumbersOf(a.Trim());
			if (ns.Count == 0)
			{
				parts.Add(a.Trim() + "（未识别）");
			}
			else
			{
				parts.Add(a.Trim() + ": " + string.Join(",", ns.Select((int n) => n.ToString("D2"))));
			}
		}
		_attrResult.Text = string.Join("\n", parts);
	}
}
