using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Practica6_CalculadoraMVVM_AnderssonBeltre.Helpers;

namespace Practica6_CalculadoraMVVM_AnderssonBeltre.ViewModels
{
    public class CalculadoraViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        // Estado de la calculadora
        private double primerNumero = 0;
        private double segundoNumero = 0;
        private string operadorActual = "";
        private bool operacionPendiente = false;

        // Propiedad Display con binding
        private string display = "0";
        public string Display
        {
            get => display;
            set
            {
                display = value;
                OnPropertyChanged();
            }
        }

        // BONUS: Colección para el Historial
        public ObservableCollection<string> Historial { get; set; }

        // Commands
        public ICommand NumberCommand { get; set; }
        public ICommand OperatorCommand { get; set; }
        public ICommand EqualsCommand { get; set; }
        public ICommand ClearCommand { get; set; }

        public CalculadoraViewModel()
        {
            Historial = new ObservableCollection<string>();

            NumberCommand = new RelayCommand<string>(OnNumber);
            OperatorCommand = new RelayCommand<string>(OnOperator);
            EqualsCommand = new RelayCommand(OnEquals);
            ClearCommand = new RelayCommand(OnClear);
        }

        private void OnNumber(string numero)
        {
            if (Display == "0" || Display == "Error" || operacionPendiente)
            {
                Display = numero;
                operacionPendiente = false;
            }
            else
            {
                Display += numero;
            }
        }

        private void OnOperator(string operador)
        {
            primerNumero = double.Parse(Display);
            operadorActual = operador;
            operacionPendiente = true;
        }

        private void OnEquals()
        {
            segundoNumero = double.Parse(Display);
            double resultado = 0;

            switch (operadorActual)
            {
                case "+":
                    resultado = primerNumero + segundoNumero;
                    break;
                case "-":
                    resultado = primerNumero - segundoNumero;
                    break;
                case "×":
                    resultado = primerNumero * segundoNumero;
                    break;
                case "÷":
                    if (segundoNumero != 0)
                        resultado = primerNumero / segundoNumero;
                    else
                    {
                        Display = "Error";
                        operacionPendiente = true;
                        return;
                    }
                    break;
            }

            Display = resultado.ToString();
            operacionPendiente = true;

            // BONUS: Agregar al historial y limitar a 5 operaciones
            string operacion = $"{primerNumero} {operadorActual} {segundoNumero} = {resultado}";
            Historial.Insert(0, operacion);

            if (Historial.Count > 5)
                Historial.RemoveAt(5);
        }

        private void OnClear()
        {
            Display = "0";
            primerNumero = 0;
            segundoNumero = 0;
            operadorActual = "";
            operacionPendiente = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}