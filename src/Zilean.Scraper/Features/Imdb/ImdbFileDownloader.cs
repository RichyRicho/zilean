namespace Zilean.Scraper.Features.Imdb;

public class ImdbFileDownloader(ILogger<ImdbFileDownloader> logger)
{
    private static readonly string _dataFilePath = Path.Combine(AppContext.BaseDirectory, "data", TitleBasicsFileName);
    private const string TitleBasicsFileName = "title.basics.tsv";
    private const string ImdbDataBaseAddress = "https://datasets.imdbws.com/";

    public async Task<string> DownloadMetadataFile(CancellationToken cancellationToken) =>
        await DownloadFileToTempPath(TitleBasicsFileName, cancellationToken);

    private async Task<string> DownloadFileToTempPath(string fileName, CancellationToken cancellationToken)
    {
        if (File.Exists(_dataFilePath))
        {
            // just under the 7 days between imports, so each import gets a new list
            if (File.GetLastWriteTimeUtc(_dataFilePath) > DateTime.UtcNow.AddDays(-6))
            {
                logger.LogInformation("IMDB data '{Filename}' already exists at {TempFile}. Will use records in that for import.", fileName, _dataFilePath);
                return _dataFilePath;
            }

            logger.LogInformation("IMDB data '{Filename}' is older than 6 days, replacing it", fileName);
        }

        try
        {
            return await Download(fileName, cancellationToken);
        }
        catch (Exception ex) when (File.Exists(_dataFilePath) && !cancellationToken.IsCancellationRequested)
        {
            // a failed import stops the whole sync, and an old list is better than no sync
            logger.LogWarning(ex, "Could not download IMDB data '{Filename}', will use the list already at {TempFile}", fileName, _dataFilePath);
            return _dataFilePath;
        }
    }

    private async Task<string> Download(string fileName, CancellationToken cancellationToken)
    {
        logger.LogInformation("Downloading IMDB data '{Filename}'", fileName);

        var client = CreateHttpClient();
        var response = await client.GetAsync($"{fileName}.gz", HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        await using var gzipStream = new GZipStream(stream, CompressionMode.Decompress);
        // the list in place stays until the new one is complete
        var partPath = _dataFilePath + ".part";
        await using var fileStream = File.Create(partPath);

        await gzipStream.CopyToAsync(fileStream, cancellationToken);

        logger.LogInformation("Downloaded IMDB data '{Filename}' to {TempFile}", fileName, _dataFilePath);

        fileStream.Close();
        File.Move(partPath, _dataFilePath, true);
        return _dataFilePath;
    }

    private static HttpClient CreateHttpClient()
    {
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri(ImdbDataBaseAddress),
            Timeout = TimeSpan.FromMinutes(30),
        };

        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("curl/7.54");
        return httpClient;
    }
}
