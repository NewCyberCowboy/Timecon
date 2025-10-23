using Timecon.Common;
using Timecon.Core.Services;

namespace Timecon.Modules.TextEditor
{
    public class TextEditorModule : BaseModule
    {
        public override string ModuleName => "Текстовый редактор";
        public override string ModuleVersion => "1.0";

        public TextEditorModule(SettingsService settingsService) : base(settingsService)
        {
            _moduleControl = new TextEditorControl(settingsService);
        }

    }
}