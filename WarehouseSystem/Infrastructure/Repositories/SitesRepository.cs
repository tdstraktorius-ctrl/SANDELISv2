using CsvHelper;
using Domain.Models;
using Infrastructure.Repositories.Interfaces;
using System.Globalization;

namespace Infrastructure.Repositories;

using Microsoft.Extensions.Configuration;

public class SitesRepository : ISitesRepository
{
    private readonly string _filePath;

    public SitesRepository(IConfiguration configuration)
    {
        _filePath = configuration.GetValue<string>("CsvFilePaths:Sites")
            ?? throw new System.ArgumentNullException(nameof(configuration), "Sites CSV file path is not configured.");
    }

    public Site Get(long id)
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var sites = csv.GetRecords<Site>().ToList();

        return sites.FirstOrDefault(site => site.Id == id);
    }

    public List<Site> List()
    {
        using var reader = new StreamReader(_filePath);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var sites = csv.GetRecords<Site>().ToList();

        return sites;
    }

    public Site Create(Site site)
    {
        using var writer = new StreamWriter(_filePath, append: true);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        if (new FileInfo(_filePath).Length == 0)
        {
            csv.WriteHeader<Site>();
            csv.NextRecord();
        }

        csv.WriteRecord(site);
        csv.NextRecord();

        return site;
    }

    public async Task UpdateAsync(Site site)
    {
        await Task.Run(() =>
        {
            var sites = List();
            var siteToUpdate = sites.FirstOrDefault(s => s.Id == site.Id);
            if (siteToUpdate != null)
            {
                siteToUpdate.Name = site.Name;

                using var writer = new StreamWriter(_filePath, append: false);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(sites);
            }
        });
    }

    public async Task DeleteAsync(int id)
    {
        await Task.Run(() =>
        {
            var sites = List();
            var siteToDelete = sites.FirstOrDefault(s => s.Id == id);
            if (siteToDelete != null)
            {
                sites.Remove(siteToDelete);
                using var writer = new StreamWriter(_filePath, append: false);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteRecords(sites);
            }
        });
    }
}