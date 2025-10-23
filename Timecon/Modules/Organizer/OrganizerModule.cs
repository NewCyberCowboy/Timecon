using Timecon.Common;
using Timecon.Core.Services;

namespace Timecon.Modules.Organizer
{
    public class OrganizerModule : BaseModule
    {
        public override string ModuleName => "Органайзер";
        public override string ModuleVersion => "1.0";

        public OrganizerModule(SettingsService settingsService) : base(settingsService)
        {
            _moduleControl = new OrganizerControl(settingsService);
        }
    }
}