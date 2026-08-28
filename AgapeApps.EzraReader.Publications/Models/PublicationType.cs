namespace AgapeApps.EzraReader.Publications.Models;

public enum PublicationType
{
    [Symbol("nwt")]
    [Category(Category.Bibles)]
    [Parser(ParserType.NewWorldTranslationParser)]
    NewWorldTranslation,

    [Symbol("ad")]
    [Category(Category.Books)]
    Aid,

    [Symbol("si")]
    [Category(Category.Books)]
    AllScripture,

    [Symbol("bt")]
    [Category(Category.Books)]
    BearingWitness,

    [Symbol("my")]
    [Category(Category.Books)]
    BibleStories,

    [Symbol("bh")]
    [Category(Category.Books)]
    BibleTeach,

    [Symbol("bw")]
    [Category(Category.Books)]
    Choosing,

    [Symbol("cl")]
    [Category(Category.Books)]
    CloseToJehovah,

    [Symbol("ce")]
    [Category(Category.Books)]
    Creation,

    [Symbol("ct")]
    [Category(Category.Books)]
    Creator,

    [Symbol("dp")]
    [Category(Category.Books)]
    DanielsProphecy,

    [Symbol("lff")]
    [Category(Category.Books)]
    EnjoyLifeForever,

    [Symbol("po")]
    [Category(Category.Books)]
    EternalPurpose,

    [Symbol("fy")]
    [Category(Category.Books)]
    FamilyHappiness,

    [Symbol("f1")]
    [Category(Category.Books)]
    FamilyLife,

    [Symbol("ka")]
    [Category(Category.Books)]
    GodsKingdomHasApproached,

    [Symbol("kr")]
    [Category(Category.Books)]
    GodsKingdomRules,

    [Symbol("lv")]
    [Category(Category.Books)]
    GodsLove,

    [Symbol("gm")]
    [Category(Category.Books)]
    GodsWord,

    [Symbol("gh")]
    [Category(Category.Books)]
    GoodNews,

    [Symbol("gt")]
    [Category(Category.Books)]
    GreatestMa,

    [Symbol("te")]
    [Category(Category.Books)]
    GreatTeacher,

    [Symbol("hp")]
    [Category(Category.Books)]
    Happiness,

    [Symbol("hs")]
    [Category(Category.Books)]
    HolySpirit,

    [Symbol("ia")]
    [Category(Category.Books)]
    Imitate,

    [Symbol("ip-l")]
    [Category(Category.Books)]
    IsaiahsProphecyI,

    [Symbol("ip-2")]
    [Category(Category.Books)]
    IsaiahsProphecyII,

    [Symbol("jd")]
    [Category(Category.Books)]
    JehovahsDay,

    [Symbol("jr")]
    [Category(Category.Books)]
    Jeremiah,

    [Symbol("jy")]
    [Category(Category.Books)]
    JesusTheWay,

    [Symbol("kc")]
    [Category(Category.Books)]
    KingdomCome,

    [Symbol("kj")]
    [Category(Category.Books)]
    KnowJehovah,

    [Symbol("kl")]
    [Category(Category.Books)]
    Knowledge,

    [Symbol("lfb")]
    [Category(Category.Books)]
    LearnFromTheBible,

    [Symbol("lp")]
    [Category(Category.Books)]
    Life,

    [Symbol("pe")]
    [Category(Category.Books)]
    LiveForever,

    [Symbol("sh")]
    [Category(Category.Books)]
    MankindsSearchTorGod,

    [Symbol("SI")]
    [Category(Category.Books)]
    MansSalvation,

    [Symbol("be")]
    [Category(Category.Books)]
    MinistrySchool,

    [Symbol("Cf")]
    [Category(Category.Books)]
    MyFollower,

    [Symbol("od")]
    [Category(Category.Books)]
    Organized,

    [Symbol("pm")]
    [Category(Category.Books)]
    ParadiseRestored,

    [Symbol("tp73")]
    [Category(Category.Books)]
    PeaceAndSecurity,

    [Symbol("jv")]
    [Category(Category.Books)]
    Proclaimers,

    [Symbol("rr")]
    [Category(Category.Books)]
    PureWorship,

    [Symbol("rs")]
    [Category(Category.Books)]
    Reasoning,

    [Symbol("lvs")]
    [Category(Category.Books)]
    RemainInGodsLove,

    [Symbol("re")]
    [Category(Category.Books)]
    RevelationClimax,

    [Symbol("sg")]
    [Category(Category.Books)]
    SchoolGuidebook,

    [Symbol("scl")]
    [Category(Category.Books)]
    ScripturesForChristianLiving,

    [Symbol("sjj")]
    [Category(Category.Books)]
    SingOutJoyfully,

    [Symbol("ssb")]
    [Category(Category.Books)]
    SingPraises,

    [Symbol("sn")]
    [Category(Category.Books)]
    SingToJehovah,

    [Symbol("snnw")]
    [Category(Category.Books)]
    SingToJehovahNewSongs,

    [Symbol("su")]
    [Category(Category.Books)]
    Survival,

    [Symbol("Ir")]
    [Category(Category.Books)]
    Teacher,

    [Symbol("bhs")]
    [Category(Category.Books)]
    TeachUs,

    [Symbol("ts")]
    [Category(Category.Books)]
    ThisLife,

    [Symbol("tp")]
    [Category(Category.Books)]
    TruePeace,

    [Symbol("tr")]
    [Category(Category.Books)]
    Truth,

    [Symbol("uw")]
    [Category(Category.Books)]
    UnitedInWorship,

    [Symbol("go")]
    [Category(Category.Books)]
    WorldGovernment,

    [Symbol("ws")]
    [Category(Category.Books)]
    WorldwideSecurity,

    [Symbol("wt")]
    [Category(Category.Books)]
    WorshipGod,

    [Symbol("yp")]
    [Category(Category.Books)]
    YoungPeopleAsk,

    [Symbol("ypl")]
    [Category(Category.Books)]
    YoungPeopleAskVolume1,

    [Symbol("yp2")]
    [Category(Category.Books)]
    YoungPeopleAskVolume2,

    [Symbol("YY")]
    [Category(Category.Books)]
    Youth,

    [Symbol("ypq")]
    [Category(Category.BrochuresAndBooklets)]
    TenQuestions,

    [Symbol("nc")]
    [Category(Category.BrochuresAndBooklets)]
    IINationsCollide,

    [Symbol("bm")]
    [Category(Category.BrochuresAndBooklets)]
    BiblesMessage,

    [Symbol("td")]
    [Category(Category.BrochuresAndBooklets)]
    BibleTopics,

    [Symbol("bq")]
    [Category(Category.BrochuresAndBooklets)]
    Blood,

    [Symbol("hb")]
    [Category(Category.BrochuresAndBooklets)]
    BloodBrochure,

    [Symbol("ba")]
    [Category(Category.BrochuresAndBooklets)]
    BookForAll,

    [Symbol("br84")]
    [Category(Category.BrochuresAndBooklets)]
    Centennial,

    [Symbol("na")]
    [Category(Category.BrochuresAndBooklets)]
    DivineName,

    [Symbol("dn")]
    [Category(Category.BrochuresAndBooklets)]
    DivineRulership,

    [Symbol("dy")]
    [Category(Category.BrochuresAndBooklets)]
    DivineVictory,

    [Symbol("dg")]
    [Category(Category.BrochuresAndBooklets)]
    DoesGodCare,

    [Symbol("je")]
    [Category(Category.BrochuresAndBooklets)]
    DoingGodsWill,

    [Symbol("ed")]
    [Category(Category.BrochuresAndBooklets)]
    Education,

    [Symbol("lffi")]
    [Category(Category.BrochuresAndBooklets)]
    EnjoyLifeorever,

    [Symbol("gc")]
    [Category(Category.BrochuresAndBooklets)]
    GodCares,

    [Symbol("gf")]
    [Category(Category.BrochuresAndBooklets)]
    GodsFriend,

    [Symbol("og")]
    [Category(Category.BrochuresAndBooklets)]
    GodsSovereignty,

    [Symbol("gl")]
    [Category(Category.BrochuresAndBooklets)]
    GoodLand,

    [Symbol("fg")]
    [Category(Category.BrochuresAndBooklets)]
    GoodNews2,

    [Symbol("bp")]
    [Category(Category.BrochuresAndBooklets)]
    Government,

    [Symbol("hf")]
    [Category(Category.BrochuresAndBooklets)]
    HappyFamily,

    [Symbol("hl")]
    [Category(Category.BrochuresAndBooklets)]
    HappyLife,

    [Symbol("hu")]
    [Category(Category.BrochuresAndBooklets)]
    HumanPlansFailing,

    [Symbol("sc")]
    [Category(Category.BrochuresAndBooklets)]
    InSearch,

    [Symbol("jl")]
    [Category(Category.BrochuresAndBooklets)]
    JehovahsWill,

    [Symbol("jt")]
    [Category(Category.BrochuresAndBooklets)]
    JehovahsWitnesses,

    [Symbol("br78")]
    [Category(Category.BrochuresAndBooklets)]
    JWBrochure,

    [Symbol("ku")]
    [Category(Category.BrochuresAndBooklets)]
    Kurukshetra,

    [Symbol("pc")]
    [Category(Category.BrochuresAndBooklets)]
    LastingPeace,

    [Symbol("dt")]
    [Category(Category.BrochuresAndBooklets)]
    Liberation,

    [Symbol("Ie")]
    [Category(Category.BrochuresAndBooklets)]
    LifeOnEarth,

    [Symbol("II")]
    [Category(Category.BrochuresAndBooklets)]
    ListenandLive,

    [Symbol("ld")]
    [Category(Category.BrochuresAndBooklets)]
    ListenToGod,

    [Symbol("mn")]
    [Category(Category.BrochuresAndBooklets)]
    LookBooklet,

    [Symbol("lmn")]
    [Category(Category.BrochuresAndBooklets)]
    LookBrochure,

    [Symbol("lmd")]
    [Category(Category.BrochuresAndBooklets)]
    LovePeople,

    [Symbol("ml")]
    [Category(Category.BrochuresAndBooklets)]
    MoreToLife,

    [Symbol("mb")]
    [Category(Category.BrochuresAndBooklets)]
    MyBibleLessons,

    [Symbol("1f")]
    [Category(Category.BrochuresAndBooklets)]
    OriginOfLife,

    [Symbol("op")]
    [Category(Category.BrochuresAndBooklets)]
    OurProblems,

    [Symbol("ph")]
    [Category(Category.BrochuresAndBooklets)]
    Pathway,

    [Symbol("brfi")]
    [Category(Category.BrochuresAndBooklets)]
    PurpleTrianglesGuide,

    [Symbol("pr")]
    [Category(Category.BrochuresAndBooklets)]
    PurposeOfLife,

    [Symbol("rk")]
    [Category(Category.BrochuresAndBooklets)]
    RealFaith,

    [Symbol("rq")]
    [Category(Category.BrochuresAndBooklets)]
    Require,

    [Symbol("rj")]
    [Category(Category.BrochuresAndBooklets)]
    ReturnToJehovah,

    [Symbol("01")]
    [Category(Category.BrochuresAndBooklets)]
    RoadToLife,

    [Symbol("la")]
    [Category(Category.BrochuresAndBooklets)]
    SatisfyingLife,

    [Symbol("sv")]
    [Category(Category.BrochuresAndBooklets)]
    SavingTheHumanRace,

    [Symbol("sj")]
    [Category(Category.BrochuresAndBooklets)]
    School,

    [Symbol("fu")]
    [Category(Category.BrochuresAndBooklets)]
    SecureFuture,

    [Symbol("SP")]
    [Category(Category.BrochuresAndBooklets)]
    SpiritsOfTheDead,

    [Symbol("th")]
    [Category(Category.BrochuresAndBooklets)]
    Teaching,

    [Symbol("yc")]
    [Category(Category.BrochuresAndBooklets)]
    TeachYourChildren,

    [Symbol("ti")]
    [Category(Category.BrochuresAndBooklets)]
    Trinity,

    [Symbol("us")]
    [Category(Category.BrochuresAndBooklets)]
    UnseenSpirits,

    [Symbol("vi")]
    [Category(Category.BrochuresAndBooklets)]
    VictoryOverDeath,

    [Symbol("Ic")]
    [Category(Category.BrochuresAndBooklets)]
    WasLifeCreated,

    [Symbol("kp")]
    [Category(Category.BrochuresAndBooklets)]
    Watch,

    [Symbol("we")]
    [Category(Category.BrochuresAndBooklets)]
    WhenSomeoneDies,

    [Symbol("ie")]
    [Category(Category.BrochuresAndBooklets)]
    WhenWeDie,

    [Symbol("wj")]
    [Category(Category.BrochuresAndBooklets)]
    WhyWorshipGod,

    [Symbol("wfg")]
    [Category(Category.BrochuresAndBooklets)]
    WisdomFromTheGospels,

    [Symbol("wi")]
    [Category(Category.BrochuresAndBooklets)]
    WorldWithoutWar,

    [Symbol("g")]
    [Category(Category.Awake)]
    Awake,

    [Symbol("wp")]
    [Category(Category.WatchtowerPublic)]
    WatchtowerPublic,

    [Symbol("w")]
    [Category(Category.WatchtowerStudyEdition)]
    WatchtowerStudy,
}

public sealed class SymbolAttribute(string symbol) : Attribute
{
    public string Symbol { get; } = symbol;
}
public sealed class CategoryAttribute(Category category) : Attribute
{
    public Category Category { get; } = category;
}
public sealed class ParserAttribute(ParserType parser) : Attribute
{
    public ParserType Parser { get; } = parser;
}

public static class PublicationExtensions
{
    public static ParserType Parser(this ParserType parser)
    {
        var fieldInfo = parser.GetType().GetField(parser.ToString());
        if (fieldInfo == null) return Models.ParserType.Normal;

        var attributes =
            (ParserAttribute[])fieldInfo.GetCustomAttributes(
                typeof(ParserAttribute), false);

        return attributes.Length > 0
            ? attributes[0].Parser
            : Models.ParserType.Normal;
    }
}