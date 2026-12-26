using System.Xml.Serialization;

[XmlRoot("Файл")]
public sealed class MspFile
{
    [XmlAttribute("ИдФайл")]
    public string? FileId { get; set; }

    [XmlAttribute("ВерсФорм")]
    public string? FormatVersion { get; set; }

    [XmlAttribute("ТипИнф")]
    public string? InformationType { get; set; }

    [XmlAttribute("ВерсПрог")]
    public string? ProgramVersion { get; set; }

    [XmlAttribute("КолДок")]
    public int DocumentCount { get; set; }

    [XmlElement("ИдОтпр")]
    public SenderInfo? Sender { get; set; }

    [XmlElement("Документ")]
    public List<MspDocument> Documents { get; set; } = [];
}

public sealed class SenderInfo
{
    [XmlElement("ФИООтв")]
    public PersonName? ResponsiblePerson { get; set; }

    [XmlAttribute("ДолжОтв")]
    public string? Position { get; set; }

    [XmlAttribute("Тлф")]
    public string? Phone { get; set; }

    [XmlAttribute("E-mail")]
    public string? Email { get; set; }
}

public sealed class PersonName
{
    [XmlAttribute("Фамилия")]
    public string? LastName { get; set; }

    [XmlAttribute("Имя")]
    public string? FirstName { get; set; }

    [XmlAttribute("Отчество")]
    public string? MiddleName { get; set; }
}

public sealed class MspDocument
{
    [XmlAttribute("ИдДок")]
    public string? Id { get; set; }

    [XmlAttribute("ДатаСост")]
    public string? CompositionDate { get; set; }

    [XmlAttribute("ДатаВклМСП")]
    public string? InclusionDate { get; set; }

    [XmlAttribute("ВидСубМСП")]
    public string? SubjectType { get; set; }

    [XmlAttribute("КатСубМСП")]
    public string? SubjectCategory { get; set; }

    [XmlAttribute("ПризНовМСП")]
    public string? NewSubjectIndicator { get; set; }

    [XmlAttribute("СведСоцПред")]
    public string? SocialEnterpriseIndicator { get; set; }

    [XmlAttribute("ССЧР")]
    public string? AverageEmployeesCount { get; set; }

    [XmlElement("ОргВклМСП")]
    public Organization? Organization { get; set; }

    [XmlElement("ИПВклМСП")]
    public IndividualEntrepreneur? IndividualEntrepreneur { get; set; }

    [XmlElement("СведМН")]
    public AddressInfo? Address { get; set; }

    [XmlElement("СвОКВЭД")]
    public ActivityInfo? DeclaredActivities { get; set; }

    [XmlElement("СвОКВЭДотч")]
    public ActivityInfo? ReportedActivities { get; set; }

    [XmlElement("СвЛиценз")]
    public List<LicenseInfo> Licenses { get; set; } = [];

    [XmlElement("СвПрод")]
    public List<ProductInfo> Products { get; set; } = [];

    [XmlElement("СвПрогПарт")]
    public List<PartnershipInfo> Partnerships { get; set; } = [];
}

public sealed class Organization
{
    [XmlAttribute("НаимОрг")]
    public string? Name { get; set; }

    [XmlAttribute("НаимОргСокр")]
    public string? ShortName { get; set; }

    [XmlAttribute("ИННЮЛ")]
    public string? Inn { get; set; }

    [XmlAttribute("ОГРН")]
    public string? Ogrn { get; set; }
}

public sealed class IndividualEntrepreneur
{
    [XmlAttribute("ИННФЛ")]
    public string? Inn { get; set; }

    [XmlAttribute("ОГРНИП")]
    public string? Ogrnip { get; set; }

    [XmlElement("ФИОИП")]
    public PersonName? Name { get; set; }
}

public sealed class AddressInfo
{
    [XmlAttribute("КодРегион")]
    public string? RegionCode { get; set; }

    [XmlElement("Регион")]
    public AddressPart? Region { get; set; }

    [XmlElement("Район")]
    public AddressPart? District { get; set; }

    [XmlElement("Город")]
    public AddressPart? City { get; set; }

    [XmlElement("НаселПункт")]
    public AddressPart? Settlement { get; set; }
}

public sealed class AddressPart
{
    [XmlAttribute("Тип")]
    public string? Type { get; set; }

    [XmlAttribute("Наим")]
    public string? Name { get; set; }
}

public sealed class ActivityInfo
{
    [XmlElement("СвОКВЭДОсн")]
    public Activity? MainActivity { get; set; }

    [XmlElement("СвОКВЭДДоп")]
    public List<Activity> AdditionalActivities { get; set; } = [];
}

public sealed class Activity
{
    [XmlAttribute("КодОКВЭД")]
    public string? Code { get; set; }

    [XmlAttribute("НаимОКВЭД")]
    public string? Name { get; set; }

    [XmlAttribute("ВерсОКВЭД")]
    public string? Version { get; set; }
}

public sealed class LicenseInfo
{
    [XmlElement("НаимЛицВД")]
    public List<string> ActivityNames { get; set; } = [];

    [XmlAttribute("СерЛиценз")]
    public string? Series { get; set; }

    [XmlAttribute("НомЛиценз")]
    public string? Number { get; set; }

    [XmlAttribute("ВидЛиценз")]
    public string? Type { get; set; }

    [XmlAttribute("ДатаЛиценз")]
    public string? IssueDate { get; set; }

    [XmlAttribute("ДатаНачЛиценз")]
    public string? StartDate { get; set; }

    [XmlAttribute("ДатаКонЛиценз")]
    public string? EndDate { get; set; }

    [XmlAttribute("ОргВыдЛиценз")]
    public string? IssuingAuthority { get; set; }

    [XmlAttribute("ДатаОстЛиценз")]
    public string? SuspensionDate { get; set; }

    [XmlAttribute("ОргОстЛиценз")]
    public string? SuspendingAuthority { get; set; }
}

public sealed class ProductInfo
{
    [XmlAttribute("КодПрод")]
    public string? Code { get; set; }

    [XmlAttribute("НаимПрод")]
    public string? Name { get; set; }

    [XmlAttribute("ПрОтнПрод")]
    public string? InnovativeIndicator { get; set; }
}

public sealed class PartnershipInfo
{
    [XmlAttribute("НаимЮЛ_ПП")]
    public string? CustomerName { get; set; }

    [XmlAttribute("ИННЮЛ_ПП")]
    public string? CustomerInn { get; set; }

    [XmlAttribute("НомДог")]
    public string? ContractNumber { get; set; }

    [XmlAttribute("ДатаДог")]
    public string? ContractDate { get; set; }
}
