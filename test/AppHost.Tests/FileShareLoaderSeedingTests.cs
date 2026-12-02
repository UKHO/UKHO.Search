using Shouldly;
using Xunit;

namespace AppHost.Tests
{
    /// <summary>
    /// Protects the import-mode orchestration contract between the data seeder and the loader.
    /// </summary>
    public sealed class FileShareLoaderSeedingTests
    {
        /// <summary>
        /// Verifies that explicit loader startup still requires successful completion of the data seeder.
        /// </summary>
        [Fact]
        public void AppHost_import_mode_waits_for_successful_seed_completion()
        {
            // Inspect the loader's own registration rather than accepting a dependency on an unrelated resource.
            var source = ReadAppHostSource();
            var loaderStart = source.IndexOf("builder.AddContainer(ServiceNames.FileShareLoader, loaderDataImage)", StringComparison.Ordinal);
            loaderStart.ShouldBeGreaterThanOrEqualTo(0);
            var loaderEnd = source.IndexOf(".WithExplicitStart();", loaderStart, StringComparison.Ordinal);
            loaderEnd.ShouldBeGreaterThan(loaderStart);
            var registration = source[loaderStart..loaderEnd];

            registration.ShouldContain(".WaitForCompletion(fileShareLoaderDataSeeder)");
            registration.ShouldContain(".WithVolume(loaderDataVolumeName, \"/data\")");
            registration.ShouldContain(".WaitFor(storageBlob)");
            registration.ShouldContain(".WaitFor(sqlServer)");
        }

        /// <summary>
        /// Verifies that an incomplete seed is retried and a failed copy cannot publish a successful completion marker.
        /// </summary>
        [Fact]
        public void AppHost_import_mode_checks_seed_completion_and_fails_on_copy_errors()
        {
            // Pin the shell safety conditions that prevent a partially populated volume from appearing ready.
            var source = ReadAppHostSource();
            source.ShouldContain("set -eu;");
            source.ShouldContain("if [ ! -f /seed/.seed.complete ] || [ ! -f ");
            source.ShouldContain("/seed/${environment}.bacpac");
            source.ShouldContain("Missing source bacpac: /data/${environment}.bacpac");
            source.ShouldContain("rm -f /seed/.seed.complete; cp -a /data/. /seed/; echo 'ok' > /seed/.seed.complete;");
        }

        /// <summary>
        /// Finds the repository's AppHost source without relying on the test runner's working directory.
        /// </summary>
        /// <returns>The hand-maintained AppHost source text.</returns>
        /// <exception cref="InvalidOperationException">The repository root cannot be located.</exception>
        private static string ReadAppHostSource()
        {
            // Follow the existing AppHost source-contract test convention by locating the solution root from the test output.
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "Search.slnx")))
                {
                    return File.ReadAllText(Path.Combine(directory.FullName, "src", "Hosts", "AppHost", "AppHost.cs"));
                }

                directory = directory.Parent;
            }

            throw new InvalidOperationException("The repository root could not be located from the test output directory.");
        }
    }
}
