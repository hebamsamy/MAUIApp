using App.Models;
using App.Repositories;

namespace App.Views;

public partial class MenuPage : ContentPage
{
	public  List<Meal> MenuItems { get; set; } 
    public MenuPage()
	{
		InitializeComponent();
        MenuItems = MealRepository.GetAll();
        myList.ItemsSource = MenuItems;
    }
}