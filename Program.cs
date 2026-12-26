var baseDirectory = AppContext.BaseDirectory;
var currentDirectoryFiles = Path.Combine(Environment.CurrentDirectory, "files");
var projectDirectoryFiles = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "..", "files"));
var inputDirectory = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Directory.Exists(currentDirectoryFiles)
        ? currentDirectoryFiles
        : projectDirectoryFiles;
var xsdPath = args.Length > 1
    ? Path.GetFullPath(args[1])
    : Path.Combine(baseDirectory, "structure-12052026.xsd");

if (!Directory.Exists(inputDirectory))
{
    Console.Error.WriteLine($"Каталог с XML-файлами не найден: {inputDirectory}");
    return 1;
}

try
{
    var schemas = MspXmlLoader.LoadSchema(xsdPath);
    long filesRead = 0;
    long filesFailed = 0;
    long documentsRead = 0;

    foreach (string xmlPath in Directory.EnumerateFiles(inputDirectory, "*.xml", SearchOption.TopDirectoryOnly))
    {
        filesRead++;

        try
        {
            MspFile file = MspXmlLoader.Load(xmlPath, schemas);
            documentsRead += file.Documents.Count;
            Console.WriteLine($"Прочитан файл: {Path.GetFileName(xmlPath)}; записей: {file.Documents.Count}");
        }
        catch (XmlValidationException ex)
        {
            filesFailed++;
            Console.Error.WriteLine($"Ошибка проверки {Path.GetFileName(xmlPath)}:");
            foreach (string error in ex.Errors)
                Console.Error.WriteLine("  " + error);
        }
        catch (Exception ex)
        {
            filesFailed++;
            Console.Error.WriteLine($"Ошибка чтения {Path.GetFileName(xmlPath)}: {ex.Message}");
        }

        if (filesRead % 1000 == 0)
            Console.WriteLine($"Обработано файлов: {filesRead}; документов: {documentsRead}; ошибок: {filesFailed}");
    }

    Console.WriteLine($"Завершено. Файлов: {filesRead}; документов: {documentsRead}; ошибок: {filesFailed}");
    return filesFailed == 0 ? 0 : 1;
}
catch (Exception ex)
{
    Console.Error.WriteLine(ex.ToString());
    return 1;
}
