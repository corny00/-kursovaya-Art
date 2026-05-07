using PhotoCenter.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhotoCenter.Presenter
{
    internal class ProfilePresenter
    {
        public string FullName => $"{User.Name} {User.Surname}";
        public string Email => User.Authorization_data?.Login ?? "";
        public string Phone => User.Phone ?? "";
        public int BonusPoints { get; set; } = 150;

        public User User { get; set; }

        public string BonusDisplay => $"{BonusPoints} баллов";
    }
}
