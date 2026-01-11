using MindCare.Views;
using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class DifficultyViewModel
    {
        private readonly string username;

        public Command<string> SelectDifficultyCommand { get; }

        public DifficultyViewModel(string username)
        {
            this.username = username;

            SelectDifficultyCommand = new Command<string>(async (difficulty) =>
            {
                await Application.Current.MainPage.Navigation.PushAsync(new GamePage(difficulty, username));
            });
        }
    }


}
