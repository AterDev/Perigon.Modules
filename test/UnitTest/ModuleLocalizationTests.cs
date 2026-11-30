using System.Globalization;
using System.Resources;
using Share;

namespace UnitTest;

public sealed class ModuleLocalizationTests
{
    [Test]
    public async Task ModuleKeys_ShouldPreserveTranslationsInBothCultures()
    {
        ResourceManager resources = new("Share.Localizer", typeof(Localizer).Assembly);
        (string Key, string English, string Chinese)[] keys =
        [
            (Localizer.System_NoPermission, "No permission to operate", "没有操作权限"),
            (Localizer.CMS_ArticleNotFound, "Article does not exist", "文章不存在"),
            (Localizer.Resource_NotFound, "Resource not found.", "资源不存在"),
            (Localizer.Audit_RecordNotFound, "The audit record was not found.", "未找到审核记录。"),
            (Localizer.Notification_NotFound, "Notification not found.", "通知不存在"),
        ];

        foreach (string language in new[] { "en-US", "zh-CN" })
        {
            CultureInfo culture = CultureInfo.GetCultureInfo(language);
            foreach ((string key, string english, string chinese) in keys)
            {
                string expected = language == "en-US" ? english : chinese;
                string? actual = resources.GetString(key, culture);
                await Assert.That(actual).IsEqualTo(expected);
            }
        }
    }
}
