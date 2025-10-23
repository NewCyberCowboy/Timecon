using Timecon.Common;
using Timecon.Core.Services;

namespace Timecon.Modules.MediaPlayer
{
    public class MediaPlayerModule : BaseModule
    {
        public override string ModuleName => "Медиаплеер";
        public override string ModuleVersion => "1.0";

        public MediaPlayerModule(SettingsService settingsService) : base(settingsService)
        {
            _moduleControl = new MediaPlayerControl(settingsService);
        }
    }
}