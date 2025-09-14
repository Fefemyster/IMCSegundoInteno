namespace IMCSegundoInteno.Models;

public class CalculadoraIMC : ContentPage
{
	public CalculadoraIMC()
	{
		Content = new VerticalStackLayout
		{
			Children = {
				new Label { HorizontalOptions = LayoutOptions.Center, VerticalOptions = LayoutOptions.Center, Text = "Welcome to .NET MAUI!"
				}
			}
		};
	}
}