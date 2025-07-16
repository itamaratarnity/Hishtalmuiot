using BindingIsFun.Models;
using static System.Net.WebRequestMethods;

namespace BindingIsFun.Views;

public partial class PokemonDetailsPage : ContentPage
{
	public Pokemon pokemon { get; set; }
    public Pokemon pokemon2 { get; set; }
    public PokemonDetailsPage()
    {
        pokemon = new Pokemon()
        {
            Name = "Bublbasaur",
            Id = 1,
            Hitpoints = 45,
            Type = "Grass",
            Location = "Kanto region,Route 2",
            ImageUrl = null
        };

        pokemon2 = new Pokemon()
        {
            Name = "Kuku",
            Id = 1,
            Hitpoints = 50,
            Type = "Shoko",
            Location = "Kanto region,Route 2",
            ImageUrl = null
        };
        InitializeComponent();
        BindingContext = this;

    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        pokemon = new Pokemon()
        {
            Name = "Bublbasaur2",
            Id = 1,
            Hitpoints = 45,
            Type = "Grass",
            Location = "Kanto region,Route 2",
            ImageUrl = @"https://raw.githubusercontent.com/PokeAPI/sprites/master/sprites/pokemon/1.png"
        };


        //-- notify chage of the full object change
        OnPropertyChanged(nameof(pokemon));
    }
}