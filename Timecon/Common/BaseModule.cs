using System.Windows.Forms;
using Timecon.Core.Interfaces;
using Timecon.Core.Services;

namespace Timecon.Common
{
    public abstract class BaseModule : IModule
    {
        protected readonly SettingsService _settingsService;
        protected UserControl _moduleControl;
        protected Panel _parentContainer;

        public abstract string ModuleName { get; }
        public abstract string ModuleVersion { get; }
        public UserControl ModuleControl => _moduleControl;

        public event Action<IModule> ModuleActivated;

        protected BaseModule(SettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public virtual void Initialize() { }
        public virtual void Shutdown() { }

        public virtual void SetParentContainer(Panel parentContainer)
        {
            _parentContainer = parentContainer;
            OnModuleActivated();
        }

        protected virtual void OnModuleActivated()
        {
            ModuleActivated?.Invoke(this);
        }

        protected void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}