using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The locale of the Amazon Lex V1 bot that is the source of the migration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<V1BotLocaleMigrationSummary>))]
public sealed class V1BotLocaleMigrationSummary : OpenStringEnum<V1BotLocaleMigrationSummary>
{
    private V1BotLocaleMigrationSummary(string value) : base(value)
    {
    }

    public static readonly V1BotLocaleMigrationSummary DeDe = new("de-DE");

    public static readonly V1BotLocaleMigrationSummary EnAu = new("en-AU");

    public static readonly V1BotLocaleMigrationSummary EnGb = new("en-GB");

    public static readonly V1BotLocaleMigrationSummary EnIn = new("en-IN");

    public static readonly V1BotLocaleMigrationSummary EnUs = new("en-US");

    public static readonly V1BotLocaleMigrationSummary Es419 = new("es-419");

    public static readonly V1BotLocaleMigrationSummary EsEs = new("es-ES");

    public static readonly V1BotLocaleMigrationSummary EsUs = new("es-US");

    public static readonly V1BotLocaleMigrationSummary FrFr = new("fr-FR");

    public static readonly V1BotLocaleMigrationSummary FrCa = new("fr-CA");

    public static readonly V1BotLocaleMigrationSummary ItIt = new("it-IT");

    public static readonly V1BotLocaleMigrationSummary JaJp = new("ja-JP");

    public static readonly V1BotLocaleMigrationSummary KoKr = new("ko-KR");

    public TResult Match<TResult>(Func<TResult> onDeDe,
        Func<TResult> onEnAu,
        Func<TResult> onEnGb,
        Func<TResult> onEnIn,
        Func<TResult> onEnUs,
        Func<TResult> onEs419,
        Func<TResult> onEsEs,
        Func<TResult> onEsUs,
        Func<TResult> onFrFr,
        Func<TResult> onFrCa,
        Func<TResult> onItIt,
        Func<TResult> onJaJp,
        Func<TResult> onKoKr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DeDe => onDeDe(),
            _ when this == EnAu => onEnAu(),
            _ when this == EnGb => onEnGb(),
            _ when this == EnIn => onEnIn(),
            _ when this == EnUs => onEnUs(),
            _ when this == Es419 => onEs419(),
            _ when this == EsEs => onEsEs(),
            _ when this == EsUs => onEsUs(),
            _ when this == FrFr => onFrFr(),
            _ when this == FrCa => onFrCa(),
            _ when this == ItIt => onItIt(),
            _ when this == JaJp => onJaJp(),
            _ when this == KoKr => onKoKr(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeDe,
        Action onEnAu,
        Action onEnGb,
        Action onEnIn,
        Action onEnUs,
        Action onEs419,
        Action onEsEs,
        Action onEsUs,
        Action onFrFr,
        Action onFrCa,
        Action onItIt,
        Action onJaJp,
        Action onKoKr,
        Action<string> otherwise)
    {
        if (this == DeDe) onDeDe();
        else if (this == EnAu) onEnAu();
        else if (this == EnGb) onEnGb();
        else if (this == EnIn) onEnIn();
        else if (this == EnUs) onEnUs();
        else if (this == Es419) onEs419();
        else if (this == EsEs) onEsEs();
        else if (this == EsUs) onEsUs();
        else if (this == FrFr) onFrFr();
        else if (this == FrCa) onFrCa();
        else if (this == ItIt) onItIt();
        else if (this == JaJp) onJaJp();
        else if (this == KoKr) onKoKr();
        else otherwise(Value);
    }
}
