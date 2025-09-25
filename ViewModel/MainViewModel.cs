using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Examen_Mvvm;
using Examen_Mvvm.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Mvvm.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // Propiedades observables para los campos de entrada
        [ObservableProperty]
        private string producto1 = string.Empty;

        [ObservableProperty]
        private string producto2 = string.Empty;

        [ObservableProperty]
        private string producto3 = string.Empty;

        // Propiedades observables para los campos calculados
        [ObservableProperty]
        private string subtotal = "0.00";

        [ObservableProperty]
        private string descuentoAplicado = "0%";

        [ObservableProperty]
        private string totalPagar = "0.00";

        [ObservableProperty]
        private string mensajeError = string.Empty;

        // Comando para calcular
        [RelayCommand]
        private void Calcular()
        {
            try
            {
                MensajeError = string.Empty;

                // Validación de campos vacíos
                if (string.IsNullOrWhiteSpace(Producto1) ||
                string.IsNullOrWhiteSpace(Producto2) ||
                string.IsNullOrWhiteSpace(Producto3))
                {
                    MensajeError = "Todos los campos de producto deben tener un valor";
                    return;
                }

                // Conversión a números decimales
                if (!decimal.TryParse(Producto1, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio1) ||
                !decimal.TryParse(Producto2, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio2) ||
                !decimal.TryParse(Producto3, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal precio3))
                {
                    MensajeError = "Los valores deben ser números válidos";
                    return;
                }

                // Validación de valores negativos
                if (precio1 < 0 || precio2 < 0 || precio3 < 0)
                {
                    MensajeError = "Los valores no pueden ser negativos";
                    return;
                }

                // Cálculo del subtotal
                decimal subtotalCalculado = precio1 + precio2 + precio3;
                Subtotal = subtotalCalculado.ToString("N2", CultureInfo.InvariantCulture);

                // Cálculo del porcentaje de descuento según los rangos
                decimal porcentajeDescuento = CalcularPorcentajeDescuento(subtotalCalculado);
                DescuentoAplicado = porcentajeDescuento == 0 ? "0%" : $"{porcentajeDescuento}%";

                // Cálculo del total a pagar
                decimal descuento = subtotalCalculado * (porcentajeDescuento / 100);
                decimal total = subtotalCalculado - descuento;
                TotalPagar = total.ToString("N2", CultureInfo.InvariantCulture);

            }
            catch (Exception ex)
            {
                MensajeError = $"Error al calcular: {ex.Message}";
            }
        }

        // Comando para limpiar
        [RelayCommand]
        private void Limpiar()
        {
            Producto1 = string.Empty;
            Producto2 = string.Empty;
            Producto3 = string.Empty;
            Subtotal = "0.00";
            DescuentoAplicado = "0%";
            TotalPagar = "0.00";
            MensajeError = string.Empty;
        }

        // Método privado para calcular el porcentaje de descuento según los rangos
        private decimal CalcularPorcentajeDescuento(decimal subtotal)
        {
            if (subtotal >= 1000 && subtotal < 5000)
                return 10;
            else if (subtotal >= 5000 && subtotal < 10000)
                return 20;
            else if (subtotal >= 10000 && subtotal < 20000)
                return 30;
            else
                return 0;
        }
    }
}