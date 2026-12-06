using PaymentProviders.Api.Mangopay.Services;
using PaymentProviders.Api.Mangopay.Transport;

namespace PaymentProviders.Api.Mangopay;

public sealed partial class MangopayApiClient
{
    public AuthenticationService Authentication { get; private set; } = null!;

    public UsersService Users { get; private set; } = null!;

    public UserRegulatoryStatusService UserRegulatoryStatus { get; private set; } = null!;

    public UserEmoneyService UserEmoney { get; private set; } = null!;

    public IdvSessionsService IdvSessions { get; private set; } = null!;

    public UserDataFormatService UserDataFormat { get; private set; } = null!;

    public KycDocumentsService KycDocuments { get; private set; } = null!;

    public UboDeclarationsService UboDeclarations { get; private set; } = null!;

    public WalletsService Wallets { get; private set; } = null!;

    public ClientWalletsService ClientWallets { get; private set; } = null!;

    public CardRegistrationsService CardRegistrations { get; private set; } = null!;

    public CardsService Cards { get; private set; } = null!;

    public PaymentMethodMetadataService PaymentMethodMetadata { get; private set; } = null!;

    public CardValidationsService CardValidations { get; private set; } = null!;

    public PayInsService PayIns { get; private set; } = null!;

    public DirectCardPayInsService DirectCardPayIns { get; private set; } = null!;

    public RecurringPayInRegistrationsService RecurringPayInRegistrations { get; private set; } = null!;

    public RecurringCardPayInsService RecurringCardPayIns { get; private set; } = null!;

    public PreauthorizationsService Preauthorizations { get; private set; } = null!;

    public ExtendedPreauthorizationsService ExtendedPreauthorizations { get; private set; } = null!;

    public WebCardPayInsService WebCardPayIns { get; private set; } = null!;

    public BankWirePayInsService BankWirePayIns { get; private set; } = null!;

    public VirtualAccountsService VirtualAccounts { get; private set; } = null!;

    public BankingAliasesService BankingAliases { get; private set; } = null!;

    public PayByBankService PayByBank { get; private set; } = null!;

    public MandatesService Mandates { get; private set; } = null!;

    public DirectDebitPayInsService DirectDebitPayIns { get; private set; } = null!;

    public ApplePayService ApplePay { get; private set; } = null!;

    public BancontactService Bancontact { get; private set; } = null!;

    public BizumService Bizum { get; private set; } = null!;

    public BlikService Blik { get; private set; } = null!;

    public GooglePayService GooglePay { get; private set; } = null!;

    public IdealService Ideal { get; private set; } = null!;

    public KlarnaService Klarna { get; private set; } = null!;

    public MbWayService MbWay { get; private set; } = null!;

    public MultibancoService Multibanco { get; private set; } = null!;

    public PayPalService PayPal { get; private set; } = null!;

    public SatispayService Satispay { get; private set; } = null!;

    public SwishService Swish { get; private set; } = null!;

    public TwintService Twint { get; private set; } = null!;

    public TransfersService Transfers { get; private set; } = null!;

    public RefundsService Refunds { get; private set; } = null!;

    public DisputesService Disputes { get; private set; } = null!;

    public DisputeDocumentsService DisputeDocuments { get; private set; } = null!;

    public RepudiationsService Repudiations { get; private set; } = null!;

    public DisputeSettlementService DisputeSettlement { get; private set; } = null!;

    public RecipientsService Recipients { get; private set; } = null!;

    public BankAccountsService BankAccounts { get; private set; } = null!;

    public PayoutsService Payouts { get; private set; } = null!;

    public ConversionRatesService ConversionRates { get; private set; } = null!;

    public QuotesService Quotes { get; private set; } = null!;

    public ConversionsService Conversions { get; private set; } = null!;

    public TransactionsService Transactions { get; private set; } = null!;

    public IntentsService Intents { get; private set; } = null!;

    public SettlementsService Settlements { get; private set; } = null!;

    public ApiResponsesService ApiResponses { get; private set; } = null!;

    public CountryAuthorizationsService CountryAuthorizations { get; private set; } = null!;

    public WebhooksService Webhooks { get; private set; } = null!;

    public EventsService Events { get; private set; } = null!;

    public ReportingService Reporting { get; private set; } = null!;

    public ReportsService Reports { get; private set; } = null!;

    public ClientService Client { get; private set; } = null!;

    private void CreateServices(MangopayTransport transport)
    {
        Authentication = new AuthenticationService(transport);
        Users = new UsersService(transport);
        UserRegulatoryStatus = new UserRegulatoryStatusService(transport);
        UserEmoney = new UserEmoneyService(transport);
        IdvSessions = new IdvSessionsService(transport);
        UserDataFormat = new UserDataFormatService(transport);
        KycDocuments = new KycDocumentsService(transport);
        UboDeclarations = new UboDeclarationsService(transport);
        Wallets = new WalletsService(transport);
        ClientWallets = new ClientWalletsService(transport);
        CardRegistrations = new CardRegistrationsService(transport);
        Cards = new CardsService(transport);
        PaymentMethodMetadata = new PaymentMethodMetadataService(transport);
        CardValidations = new CardValidationsService(transport);
        PayIns = new PayInsService(transport);
        DirectCardPayIns = new DirectCardPayInsService(transport);
        RecurringPayInRegistrations = new RecurringPayInRegistrationsService(transport);
        RecurringCardPayIns = new RecurringCardPayInsService(transport);
        Preauthorizations = new PreauthorizationsService(transport);
        ExtendedPreauthorizations = new ExtendedPreauthorizationsService(transport);
        WebCardPayIns = new WebCardPayInsService(transport);
        BankWirePayIns = new BankWirePayInsService(transport);
        VirtualAccounts = new VirtualAccountsService(transport);
        BankingAliases = new BankingAliasesService(transport);
        PayByBank = new PayByBankService(transport);
        Mandates = new MandatesService(transport);
        DirectDebitPayIns = new DirectDebitPayInsService(transport);
        ApplePay = new ApplePayService(transport);
        Bancontact = new BancontactService(transport);
        Bizum = new BizumService(transport);
        Blik = new BlikService(transport);
        GooglePay = new GooglePayService(transport);
        Ideal = new IdealService(transport);
        Klarna = new KlarnaService(transport);
        MbWay = new MbWayService(transport);
        Multibanco = new MultibancoService(transport);
        PayPal = new PayPalService(transport);
        Satispay = new SatispayService(transport);
        Swish = new SwishService(transport);
        Twint = new TwintService(transport);
        Transfers = new TransfersService(transport);
        Refunds = new RefundsService(transport);
        Disputes = new DisputesService(transport);
        DisputeDocuments = new DisputeDocumentsService(transport);
        Repudiations = new RepudiationsService(transport);
        DisputeSettlement = new DisputeSettlementService(transport);
        Recipients = new RecipientsService(transport);
        BankAccounts = new BankAccountsService(transport);
        Payouts = new PayoutsService(transport);
        ConversionRates = new ConversionRatesService(transport);
        Quotes = new QuotesService(transport);
        Conversions = new ConversionsService(transport);
        Transactions = new TransactionsService(transport);
        Intents = new IntentsService(transport);
        Settlements = new SettlementsService(transport);
        ApiResponses = new ApiResponsesService(transport);
        CountryAuthorizations = new CountryAuthorizationsService(transport);
        Webhooks = new WebhooksService(transport);
        Events = new EventsService(transport);
        Reporting = new ReportingService(transport);
        Reports = new ReportsService(transport);
        Client = new ClientService(transport);
    }
}
