namespace App.Views;

[QueryProperty(nameof(MealId), "Id")]
public partial class MealDetailsPage : ContentPage
{
	public int MealId { get; set; }
	public MealDetailsPage()
	{
		InitializeComponent();

	}
}