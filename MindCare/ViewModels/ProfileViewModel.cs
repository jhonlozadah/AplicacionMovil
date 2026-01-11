using MindCare.Models;
using MindCare.Services;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;

namespace MindCare.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private User _user;

        private string email;
        private string password;

        public string FirstName => _user?.FirstName;
        public string LastName => _user?.LastName;
        public string Username => _user?.Username;

        public string Email
        {
            get => email;
            set
            {
                if (email != value)
                {
                    email = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Password
        {
            get => password;
            set
            {
                if (password != value)
                {
                    password = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool isEditing = false;
        public bool IsEditing => isEditing;

        public bool IsUsernameEditable => isEditing;
        public bool IsEmailEditable => isEditing;
        public bool IsNameEditable => false;
        public bool IsPasswordEditable => false;

        private string botonTexto = "Actualizar Perfil";
        public string BotonTexto
        {
            get => botonTexto;
            set
            {
                if (botonTexto != value)
                {
                    botonTexto = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand GuardarCommand { get; }
        public ICommand CambiarPasswordCommand { get; }

        public ProfileViewModel(string username)
        {
            GuardarCommand = new Command(async () => await AlternarModoEdicion());
            CambiarPasswordCommand = new Command(async () => await CambiarPassword());
            _ = CargarUsuarioActual(username);
        }

        private async Task CargarUsuarioActual(string username)
        {
            var db = await UserDatabase.Inicializar();
            _user = await db.ObtenerUsuarioPorUsernameAsync(username);

            if (_user == null)
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Usuario no encontrado", "OK");
                return;
            }

            Email = _user.Email;
            Password = _user.Password;

            OnPropertyChanged(nameof(FirstName));
            OnPropertyChanged(nameof(LastName));
            OnPropertyChanged(nameof(Username));
        }

        private async Task AlternarModoEdicion()
        {
            if (!isEditing)
            {
                isEditing = true;
                BotonTexto = "Guardar Cambios";
            }
            else
            {
                if (_user != null)
                {
                    _user.Email = Email;
                    _user.Password = Password;

                    var db = await UserDatabase.Inicializar();
                    await db.UpdateUserAsync(_user);

                    await Application.Current.MainPage.DisplayAlert("Éxito", "Perfil actualizado correctamente", "OK");
                }

                isEditing = false;
                BotonTexto = "Actualizar Perfil";
            }

            OnPropertyChanged(nameof(IsEditing));
            OnPropertyChanged(nameof(IsUsernameEditable));
            OnPropertyChanged(nameof(IsEmailEditable));
            OnPropertyChanged(nameof(IsNameEditable));
            OnPropertyChanged(nameof(IsPasswordEditable));
            OnPropertyChanged(nameof(BotonTexto));
        }

        private async Task CambiarPassword()
        {
            await Application.Current.MainPage.Navigation.PushAsync(new Views.ChangePasswordPage(_user));
        }
    }
}
