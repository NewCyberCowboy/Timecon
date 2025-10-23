using Timecon.Common;
using Timecon.Core.Services;

namespace Timecon.Modules.GraphicEditor
{
    public class GraphicEditorModule : BaseModule
    {
        public override string ModuleName => "Графический редактор";
        public override string ModuleVersion => "1.0";

        public GraphicEditorModule(SettingsService settingsService) : base(settingsService)
        {
            _moduleControl = new GraphicEditorControl(settingsService);
        }
    }
}