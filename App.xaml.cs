
using Examen_Mvvm;

namespace Examen_Mvvm_
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}