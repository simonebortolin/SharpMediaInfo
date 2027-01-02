using Microsoft.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SharpMediaInfo.Generator.Tests
{
    /// <summary>
    /// Compares generated sources with the files committed under Snapshots/. A mismatch writes a
    /// .received.cs next to the .verified.cs; run the tests with UPDATE_SNAPSHOTS=1 to accept the changes.
    /// </summary>
    internal static class Snapshot
    {
        private static readonly bool Update = Environment.GetEnvironmentVariable("UPDATE_SNAPSHOTS") == "1";

        public static async Task Match(string snapshotSet, IEnumerable<GeneratedSourceResult> sources)
        {
            var directory = Path.Combine(ProjectDirectory(), "Snapshots", snapshotSet);
            var mismatches = new List<string>();

            foreach (var source in sources)
            {
                var text = source.SourceText.ToString();

                // The generator promises CRLF on every OS; the files are compared ignoring line
                // endings, since git may check them out either way.
                await Assert.That(text.Replace("\r\n", "").Contains('\n')).IsFalse();

                var actual = NormalizeNewLines(text);
                var name = source.HintName.Replace(".g.cs", "");
                var verified = Path.Combine(directory, $"{name}.verified.cs");
                var received = Path.Combine(directory, $"{name}.received.cs");

                File.Delete(received);

                if (Update)
                    await File.WriteAllTextAsync(verified, actual);
                else if (!File.Exists(verified) || NormalizeNewLines(await File.ReadAllTextAsync(verified)) != actual)
                {
                    await File.WriteAllTextAsync(received, actual);
                    mismatches.Add(received);
                }
            }

            await Assert.That(string.Join(Environment.NewLine, mismatches)).IsEqualTo("");
        }

        private static string NormalizeNewLines(string text) => text.Replace("\r\n", "\n");

        private static string ProjectDirectory([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;
    }
}
