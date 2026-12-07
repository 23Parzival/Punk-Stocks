using Punk_Stocks.Models.Enums;
using System;
using System.Globalization;
using System.Threading;

namespace Punk_Stocks.Services
{
    internal static class LanguageManager
    {
        private static readonly string[] CultureNames = { "en-CA", "fr-CA", "es-ES" };

        private static readonly string[] NativeNames = { "English", "Français", "Español" };

        private static CultureInfo culture;

        public static AppLanguage Current { get; private set; }
        public static event EventHandler LanguageChanged;

        static LanguageManager()
        {
            UseCulture(AppLanguage.English);
        }

        public static void SetLanguage(AppLanguage language)
        {
            UseCulture(language);
            LanguageChanged?.Invoke(null, EventArgs.Empty);
        }

        public static AppLanguage Next(AppLanguage language)
        {
            return (AppLanguage)(((int)language + 1) % CultureNames.Length);
        }

        public static string NativeName(AppLanguage language)
        {
            return NativeNames[(int)language];
        }

        public static string Get(string key)
        {
            return Properties.Resources.ResourceManager.GetString(key, culture) ?? key;
        }

        public static string Format(string key, params object[] args)
        {
            return string.Format(Get(key), args);
        }

        private static void UseCulture(AppLanguage language)
        {
            Current = language;

            culture = (CultureInfo)CultureInfo.GetCultureInfo(CultureNames[(int)language]).Clone();
            culture.NumberFormat.CurrencySymbol = "$";

            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            SetThreadCulture();

            SynchronizationContext uiContext = SynchronizationContext.Current;
            if (uiContext != null)
            {
                using (ExecutionContext.SuppressFlow())
                    uiContext.Post(state => SetThreadCulture(), null);
            }
        }

        private static void SetThreadCulture()
        {
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }
    }
}
