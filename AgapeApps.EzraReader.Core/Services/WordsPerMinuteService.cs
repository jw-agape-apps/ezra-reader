namespace AgapeApps.EzraReader.Core.Services;

public sealed class WordsPerMinuteService(IServiceProvider serviceProvider)
{
    public int WordsPerMinute
    {
        get
        {
            var settingsRepository = serviceProvider.GetService<IAppSettingsRepository>();
            var entity = settingsRepository.GetByName(AppSettingsName.WordsPerMinute);
            if (entity == null)
                Settings.WordsPerMinute = 250; // default value
            else
                Settings.WordsPerMinute = entity.Value.ToInt();
            return Settings.WordsPerMinute;
        }
        set
        {
            if (value < 10 || value > 1000) return; 
            Settings.WordsPerMinute = value;

            var settingsRepository = serviceProvider.GetService<IAppSettingsRepository>();
            var entity = settingsRepository.GetByName(AppSettingsName.WordsPerMinute);
            if (entity == null)
            {
                entity = new()
                {
                    Name = AppSettingsName.WordsPerMinute.ToString(),
                    Value = value.ToString(),
                };
                settingsRepository.Insert(entity);
            }
            else
            {
                entity.Value = value.ToString();
                settingsRepository.Update(entity);
            }
        }
    }

    public void Decrease()
    {
        if (WordsPerMinute <= 10) return;
        WordsPerMinute = (WordsPerMinute - 25);
    }

    public void Increase()
    {
        if (WordsPerMinute > 1000) return;
        WordsPerMinute = (WordsPerMinute + 25);
    }
}
