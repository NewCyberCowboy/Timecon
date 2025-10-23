using System.Windows.Forms;

namespace Timecon.Core.Interfaces
{
    public interface IModule
    {
        string ModuleName { get; }
        string ModuleVersion { get; }
        UserControl ModuleControl { get; }
        void Initialize();
        void Shutdown();
        event Action<IModule> ModuleActivated;
        void SetParentContainer(Panel parentContainer);
    }
}