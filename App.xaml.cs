using lgavidiaS5.Clases;
using lgavidiaS5.Models;

namespace lgavidiaS5
{
    public partial class App : Application
    {
        public static Clases.PersonRepository personRepo { get; set; }
        public App(PersonRepository personRepository)
        {
            InitializeComponent();
            personRepo = personRepository;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Vistas.vPersona());
        }
    }
}