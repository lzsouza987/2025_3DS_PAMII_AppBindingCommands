using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AppBindingCommands.ViewModels
{
    public class UsuarioViewModel : INotifyPropertyChanged
    {
        public UsuarioViewModel() 
        {
            ShowMessageCommand = new Command(ShowMessage);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        //CTRL + R,E --> Cria propriedade
        private string name = string.Empty;//atributo

        //propriedade
        public string Name 
        { 
            get => name;
            set 
            { 
                name = value; 
                OnPropertyChanged(nameof(Name));
                OnPropertyChanged(nameof(DisplayName));
            } 
        }

        public string DisplayName => $"Nome digitado: {Name}";
             

        private string displayMessage = string.Empty;
        public string DisplayMessage 
        { 
            get => displayMessage;
            set
            {
                if(displayMessage == value) 
                    return;

                displayMessage = value;
                OnPropertyChanged(nameof(DisplayMessage));
            }                     
        }
        //
        public ICommand ShowMessageCommand { get; }

        public void ShowMessage()
        {
            DateTime data = DateTime.Now;
            DisplayMessage = $"Boa noite {Name}, Hoje é {data}";
        }




    }
}
