using System;
using System.Collections.Generic;
using System.Text;

namespace MindCare.Views
{
    public interface INotificationService
    {
        void ShowNotification(string title, string message);
    }
}
