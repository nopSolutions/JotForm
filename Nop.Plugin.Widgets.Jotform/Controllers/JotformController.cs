using Microsoft.AspNetCore.Mvc;
using Nop.Core;
using Nop.Plugin.Widgets.Jotform.Models;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Messages;
using Nop.Services.Security;
using Nop.Web.Framework;
using Nop.Web.Framework.Controllers;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Widgets.Jotform.Controllers
{
    [Area(AreaNames.Admin)]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    public class JotformController : BasePluginController
    {
        #region Fields

        private readonly ILocalizationService _localizationService;
        private readonly INotificationService _notificationService;
        private readonly IPermissionService _permissionService;
        private readonly ISettingService _settingService;
        private readonly IStoreContext _storeContext;

        #endregion

        #region Ctor

        public JotformController(ILocalizationService localizationService,
            INotificationService notificationService,
            IPermissionService permissionService,
            ISettingService settingService,
            IStoreContext storeContext)
        {
            _localizationService = localizationService;
            _notificationService = notificationService;
            _permissionService = permissionService;
            _settingService = settingService;
            _storeContext = storeContext;
        }

        #endregion

        #region Methods

        public IActionResult Configure()
        {
            if (!_permissionService.Authorize(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            //load settings for a chosen store scope
            var store = _storeContext.ActiveStoreScopeConfiguration;
            var jotformSettings = _settingService.LoadSetting<JotformSettings>(store);

            var model = new ConfigurationModel
            {
                Enabled = jotformSettings.Enabled,
                EmbedCode = jotformSettings.EmbedCode
            };

            if (store > 0)
            {
                model.Enabled_OverrideForStore = _settingService.SettingExists(jotformSettings, x => x.Enabled, store);
                model.EmbedCode_OverrideForStore = _settingService.SettingExists(jotformSettings, x => x.EmbedCode, store);
            }

            return View("~/Plugins/Widgets.Jotform/Views/Configure.cshtml", model);
        }

        [HttpPost]
        public IActionResult Configure(ConfigurationModel model)
        {
            if (!_permissionService.Authorize(StandardPermissionProvider.ManageWidgets))
                return AccessDeniedView();

            if (!ModelState.IsValid)
                return Configure();

            var store = _storeContext.ActiveStoreScopeConfiguration;
            var jotformSettings = _settingService.LoadSetting<JotformSettings>(store);
            jotformSettings.EmbedCode = model.EmbedCode;
            jotformSettings.Enabled = model.Enabled;

            _settingService.SaveSettingOverridablePerStore(jotformSettings, x => x.Enabled, model.Enabled_OverrideForStore, store, false);
            _settingService.SaveSettingOverridablePerStore(jotformSettings, x => x.EmbedCode, model.EmbedCode_OverrideForStore, store, false);
            _settingService.ClearCache();

            _notificationService.SuccessNotification(_localizationService.GetResource("Admin.Plugins.Saved"));

            return Configure();
        }

        #endregion
    }
}