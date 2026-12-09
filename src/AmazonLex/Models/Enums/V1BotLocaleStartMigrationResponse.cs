using System;
using System.Text.Json.Serialization;
using AmazonLex.Core.Enum;

namespace AmazonLex.Models.Enums;

/// <summary>
/// The locale used for the Amazon Lex V1 bot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<V1BotLocaleStartMigrationResponse>))]
public sealed class V1BotLocaleStartMigrationResponse : OpenStringEnum<V1BotLocaleStartMigrationResponse>
{
    private V1BotLocaleStartMigrationResponse(string value) : base(value)
    {
    }

    public static readonly V1BotLocaleStartMigrationResponse DeDe = new("de-DE");

    public static readonly V1BotLocaleStartMigrationResponse EnAu = new("en-AU");

    public static readonly V1BotLocaleStartMigrationResponse EnGb = new("en-GB");

    public static readonly V1BotLocaleStartMigrationResponse EnIn = new("en-IN");

    public static readonly V1BotLocaleStartMigrationResponse EnUs = new("en-US");

    public static readonly V1BotLocaleStartMigrationResponse Es419 = new("es-419");

    public static readonly V1BotLocaleStartMigrationResponse EsEs = new("es-ES");

    public static readonly V1BotLocaleStartMigrationResponse EsUs = new("es-US");

    public static readonly V1BotLocaleStartMigrationResponse FrFr = new("fr-FR");

    public static readonly V1BotLocaleStartMigrationResponse FrCa = new("fr-CA");

    public static readonly V1BotLocaleStartMigrationResponse ItIt = new("it-IT");

    public static readonly V1BotLocaleStartMigrationResponse JaJp = new("ja-JP");

    public static readonly V1BotLocaleStartMigrationResponse KoKr = new("ko-KR");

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
