using PublicServiceManager.Models;

namespace PublicServiceManager.ViewModels
{
    public class UserViewModel : BaseViewModel
    {
        private User _user = new();

        public User User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }
    }
}