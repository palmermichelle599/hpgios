using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using HeCaiHPG.Services;

namespace HeCaiHPG.Pages;

public class HomePage : ContentPage
{
	public HomePage()
	{
		Title = "红苹果";
		BackgroundColor = Color.FromArgb("#F6F2EA");

		Label title = new Label
		{
			Text = "红苹果 · iOS 版",
			FontSize = 26,
			FontAttributes = FontAttributes.Bold,
			TextColor = Color.FromArgb("#B71C1C"),
			HorizontalOptions = LayoutOptions.Center,
			Margin = new Thickness(0, 20, 0, 4)
		};
		Label sub = new Label
		{
			Text = "v0.1 数据查看版（方案 / 记录 / 属性）",
			FontSize = 13,
			TextColor = Color.FromArgb("#8A7F70"),
			HorizontalOptions = LayoutOptions.Center,
			Margin = new Thickness(0, 0, 0, 24)
		};

		VerticalStackLayout stack = new VerticalStackLayout
		{
			Spacing = 12,
			Padding = new Thickness(20, 10)
		};
		stack.Children.Add(title);
		stack.Children.Add(sub);
		stack.Children.Add(MakeButton("📑  方案目录", "查看全部方案（指令文本）", async () =>
			await Navigation.PushAsync(new ListPage("方案目录", HpgData.GroupPlan))));
		stack.Children.Add(MakeButton("🏆  开奖记录", "香港彩 / 新澳门 历史记录", async () =>
			await Navigation.PushAsync(new ListPage("开奖记录", HpgData.GroupRecord))));
		stack.Children.Add(MakeButton("🧩  属性与参数", "内置属性 / 参数 / 自定属性", async () =>
			await Navigation.PushAsync(new ListPage("属性与参数", HpgData.GroupAttr))));
		stack.Children.Add(MakeButton("🔄  属性转换", "号码 ↔ 属性值（基于内置属性表）", async () =>
			await Navigation.PushAsync(new ConvertPage())));
		stack.Children.Add(MakeButton("🧮  公式库与幻方", "公式库 / 幻方组 / 规律参数", async () =>
			await Navigation.PushAsync(new ListPage("公式库与幻方", HpgData.GroupFormula, HpgData.GroupMagic, HpgData.GroupRule))));

		Content = new ScrollView { Content = stack };
	}

	private View MakeButton(string text, string desc, Func<Task> onClick)
	{
		Button button = new Button
		{
			Text = text,
			FontSize = 17,
			HeightRequest = 56,
			CornerRadius = 12,
			BackgroundColor = Colors.White,
			TextColor = Color.FromArgb("#3A2E2A"),
			BorderColor = Color.FromArgb("#E3D9C8"),
			BorderWidth = 1,
			HorizontalOptions = LayoutOptions.Fill
		};
		button.Clicked += async delegate { await onClick(); };
		return button;
	}
}
