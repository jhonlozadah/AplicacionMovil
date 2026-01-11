using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MindCare.Models
{
    public class CardModel : INotifyPropertyChanged
    {
        private string imageName;
        public string ImageName
        {
            get => imageName;
            set
            {
                if (imageName != value)
                {
                    imageName = value;
                    OnPropertyChanged(nameof(ImageName));
                    OnPropertyChanged(nameof(Image));
                }
            }
        }

        public string Image => $"{ImageName}.png";

        private bool isFlipped;
        public bool IsFlipped
        {
            get => isFlipped;
            set
            {
                if (isFlipped != value)
                {
                    isFlipped = value;
                    OnPropertyChanged(nameof(IsFlipped));
                }
            }
        }

        private bool isMatched;
        public bool IsMatched
        {
            get => isMatched;
            set
            {
                if (isMatched != value)
                {
                    isMatched = value;
                    OnPropertyChanged(nameof(IsMatched));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
