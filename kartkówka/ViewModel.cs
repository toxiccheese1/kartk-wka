using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace kartkówka
{
    internal class ViewModel : INotifyPropertyChanged
    {
        private string imie, nazwisko, email;
        private int telefon;
        public ViewModel()
        {
            imie = " ";
            nazwisko= " ";
            email = " ";
            telefon = 0;
        }

        public event PropertyChangedEventHandler PropertyChanged;//deklaruje propertychanged
        public string Imie//ustawia wartość 
        {
            get => imie;
            set
            {
                if(imie != value)
                {
                    imie = value;
                    OnPropertyChanged(nameof(Imie));
                }
            }
        }
        public string Nazwisko
        {
            get => nazwisko;
            set
            {
                if (nazwisko != value)
                {
                    nazwisko = value;
                    OnPropertyChanged(nameof(Nazwisko));
                }
            }
        }
        public string Email
        {
            get => email;
            set
            {
                if (email != value)
                {
                    email = value;
                    OnPropertyChanged(nameof(Email));
                }
            }
        }
        public int Telefon
        {
            get => telefon;
            set
            {
                if (telefon != value)
                {
                    telefon = value;
                    OnPropertyChanged(nameof(Telefon));
                }
            }
        }
        protected void OnPropertyChanged(string propertyname)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyname));
        }
        /**************************************************
nazwa funkcji:         <OnPropertyChanged>
opis funkcji:          <funkcja obsługuje wartości propertychanged>
parametry:             <propertyname>
                       <brak>
zwracany typ i opis:   <brak>
autor:                 <00000000000>
**************************************************/
    }
}
