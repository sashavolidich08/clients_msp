using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

public sealed class XmlValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public XmlValidationException(IReadOnlyList<string> errors)
        : base("XML-файл не соответствует XSD-схеме.")
    {
        Errors = errors;
    }
}

public static class MspXmlLoader
{
    private static readonly XmlSerializer Serializer = new(typeof(MspFile));

    public static XmlSchemaSet LoadSchema(string xsdPath)
    {
        if (!File.Exists(xsdPath))
            throw new FileNotFoundException("XSD-схема не найдена.", xsdPath);

        var schemas = new XmlSchemaSet { XmlResolver = null };
        schemas.Add(null, xsdPath);
        schemas.Compile();
        return schemas;
    }

    public static MspFile Load(string xmlPath, XmlSchemaSet schemas)
    {
        if (!File.Exists(xmlPath))
            throw new FileNotFoundException("XML-файл не найден.", xmlPath);

        ArgumentNullException.ThrowIfNull(schemas);

        var validationErrors = new List<string>();
        var readerSettings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            ValidationType = ValidationType.Schema,
            Schemas = schemas
        };
        readerSettings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
        readerSettings.ValidationEventHandler += (_, eventArgs) =>
        {
            var location = eventArgs.Exception?.LineNumber is > 0
                ? $"строка {eventArgs.Exception.LineNumber}, позиция {eventArgs.Exception.LinePosition}: "
                : string.Empty;

            validationErrors.Add(location + eventArgs.Message);
        };

        using var reader = XmlReader.Create(xmlPath, readerSettings);
        if (Serializer.Deserialize(reader) is not MspFile file)
            throw new InvalidOperationException("Не удалось десериализовать XML-файл.");

        if (validationErrors.Count > 0)
            throw new XmlValidationException(validationErrors);

        if (file.Documents.Count != file.DocumentCount)
            throw new InvalidOperationException(
                $"КолДок={file.DocumentCount}, фактическое количество документов={file.Documents.Count}.");

        return file;
    }
}
