using System.Diagnostics;

namespace Testalume.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class BrowserFlowTests(ApiFactory factory)
{
    [Fact]
    [Trait("Category", "Browser")]
    public async Task PublishedResourceIsAvailableThroughTheWeb()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "api_rest.csproj")))
            root = root.Parent;
        Assert.NotNull(root);

        var name = $"testalume_e2e_{Guid.NewGuid():N}";
        var directory = Path.Combine(Path.GetTempPath(), name);
        Assert.False(Directory.Exists(directory));
        Directory.CreateDirectory(directory);

        try
        {
            var start = new ProcessStartInfo
            {
                FileName = OperatingSystem.IsWindows() ? "cmd.exe" : "npm",
                WorkingDirectory = Path.Combine(root.FullName, "web"),
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            foreach (var argument in OperatingSystem.IsWindows()
                ? new[] { "/d", "/s", "/c", "npm.cmd run e2e" }
                : new[] { "run", "e2e" })
                start.ArgumentList.Add(argument);

            start.Environment["TESTALUME_TEST_DATABASE_CONNECTIONSTRING"] = factory.ConnectionString;
            start.Environment["TESTALUME_TEST_LEGACY_CONNECTIONSTRING"] =
                $"Data Source={Path.Combine(directory, name + ".db")}";
            start.Environment["TESTALUME_TEST_EMAIL_DIRECTORY"] = Path.Combine(directory, name);

            using var process = Process.Start(start) ?? throw new InvalidOperationException("Failed to start browser tests.");
            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            try
            {
                await process.WaitForExitAsync(timeout.Token);
            }
            catch (OperationCanceledException) when (timeout.IsCancellationRequested)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
                throw;
            }

            Assert.True(process.ExitCode == 0, $"Browser test failed.\n{await output}\n{await error}");
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }
}
