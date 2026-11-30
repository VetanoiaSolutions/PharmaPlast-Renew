using Microsoft.EntityFrameworkCore;
using Pharmaplast.Infrastructure.Persistence;
using Pharmaplast.WpImporter;

// Usage (see scripts/import-wordpress.ps1):
//   Full import:
//     dotnet run --project tools/Pharmaplast.WpImporter -- --wp "<conn to restored WP db>" --target "<conn to new db>"
//          --uploads-source "<wp-content/uploads folder>" --uploads-target "<new uploads folder>" [--prefix wpqh_] [--reset]
//          [--translations <folder with ar.json, fr.json...>]
//   Translations only (keeps everything else, including admin edits):
//     dotnet run --project tools/Pharmaplast.WpImporter -- --translations-only --target "<conn>" --translations "<folder>"
string? Arg(string name) { var i = Array.IndexOf(args, name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }

if (args.Contains("--translations-only"))
{
    var target = Arg("--target");
    var folder = Arg("--translations");
    if (target == null || folder == null || !Directory.Exists(folder))
    {
        Console.Error.WriteLine("Usage: --translations-only --target <conn> --translations <folder>");
        return 2;
    }
    await using var tdb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(target).Options);
    await tdb.Database.MigrateAsync();
    Console.WriteLine(await TranslationSeeder.ApplyAsync(tdb, folder));
    return 0;
}

var options = ImportOptions.Parse(args);
if (options == null)
{
    Console.Error.WriteLine("Usage: --wp <conn> --target <conn> --uploads-source <dir> --uploads-target <dir> [--prefix wpqh_] [--reset] [--translations <folder>]");
    return 2;
}

var dbOptions = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(options.TargetConnection).Options;
await using var db = new AppDbContext(dbOptions);

Console.WriteLine("Applying migrations to the target database...");
await db.Database.MigrateAsync();

var importer = new WordPressImporter(options, db);
var result = await importer.RunAsync();

var translations = Arg("--translations");
if (result == 0 && translations != null && Directory.Exists(translations))
{
    Console.WriteLine("Applying translations...");
    Console.WriteLine(await TranslationSeeder.ApplyAsync(db, translations));
}
return result;
