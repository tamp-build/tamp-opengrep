namespace Tamp.OpenGrep;

/// <summary>
/// Settings for <see cref="OpenGrep.Scan"/>. Wave 1 default: emit SARIF
/// because DefectDojo consumes SARIF as its primary scan_type.
/// </summary>
public sealed class OpenGrepScanSettings
{
    /// <summary>Target paths to scan (files or directories). At least one is required.</summary>
    public List<string> Targets { get; } = new();

    /// <summary>Rule configurations: file path, directory path, or registry locator (e.g. <c>auto</c>, <c>p/owasp-top-ten</c>).</summary>
    public List<string> Configs { get; } = new();

    /// <summary>Path to write the SARIF output to. When null, results stream to stdout.</summary>
    public string? OutputFile { get; set; }

    /// <summary>Emit SARIF format. On by default — the Wave 1 chain depends on it.</summary>
    public bool Sarif { get; set; } = true;

    /// <summary>
    /// Baseline mode: only report findings that are NEW compared to the
    /// commit at this git ref. Maps to <c>--baseline-commit</c>. Pass a
    /// git SHA, branch, or tag — opengrep diffs against it.
    /// </summary>
    public string? BaselineCommit { get; set; }

    /// <summary>
    /// Optional severity floor: run the rules at this level and above.
    /// </summary>
    /// <remarks>
    /// <para>
    /// opengrep's <c>--severity</c> is not a floor. It selects rules whose severity is exactly
    /// the one named, and it can be repeated. So the floor is expanded:
    /// <see cref="OpenGrepSeverity.Warning"/> emits <c>--severity=WARNING --severity=ERROR</c>,
    /// <see cref="OpenGrepSeverity.Error"/> emits <c>--severity=ERROR</c>, and
    /// <see cref="OpenGrepSeverity.Info"/>, the lowest level, emits no flag, because opengrep
    /// runs every applicable rule without one.
    /// </para>
    /// <para>
    /// <b>A floor of Warning or Error also skips every rule that declares <c>LOW</c>,
    /// <c>MEDIUM</c>, <c>HIGH</c> or <c>CRITICAL</c>.</b> Rules may use those names, but
    /// <c>--severity</c> accepts only <c>INFO</c>, <c>WARNING</c> and <c>ERROR</c> (checked on
    /// opengrep 1.22.0, 1.33.1 and 2.2.0), so there is no way to ask for them. If your rule
    /// packs use them, leave this null and filter the SARIF output instead.
    /// </para>
    /// </remarks>
    public OpenGrepSeverity? SeverityThreshold { get; set; }

    /// <summary>Exclude glob patterns (relative to repo root).</summary>
    public List<string> Excludes { get; } = new();

    /// <summary>Max bytes per target file. Default is the tool's default (1 MB); raise for large generated files.</summary>
    public long? MaxTargetBytes { get; set; }

    /// <summary>Suppress non-finding output (banners, progress).</summary>
    public bool Quiet { get; set; }

    /// <summary>
    /// Disable opengrep's outbound version-check call. On by default — the
    /// Wave 1 stance is air-gap friendliness; federal targets often
    /// disallow outbound network calls from build runners.
    /// </summary>
    public bool DisableVersionCheck { get; set; } = true;

    public string? WorkingDirectory { get; set; }
    public Dictionary<string, string> EnvironmentVariables { get; } = new();

    // -- Fluent setters --
    public OpenGrepScanSettings AddTarget(string path) { Targets.Add(path); return this; }
    public OpenGrepScanSettings AddTargets(IEnumerable<string> paths) { Targets.AddRange(paths); return this; }
    public OpenGrepScanSettings AddConfig(string config) { Configs.Add(config); return this; }
    public OpenGrepScanSettings AddConfigs(IEnumerable<string> configs) { Configs.AddRange(configs); return this; }
    public OpenGrepScanSettings SetOutputFile(string? path) { OutputFile = path; return this; }
    public OpenGrepScanSettings SetSarif(bool v) { Sarif = v; return this; }
    public OpenGrepScanSettings SetBaselineCommit(string? gitRef) { BaselineCommit = gitRef; return this; }
    public OpenGrepScanSettings SetSeverityThreshold(OpenGrepSeverity? severity) { SeverityThreshold = severity; return this; }
    public OpenGrepScanSettings AddExclude(string pattern) { Excludes.Add(pattern); return this; }
    public OpenGrepScanSettings SetMaxTargetBytes(long? bytes) { MaxTargetBytes = bytes; return this; }
    public OpenGrepScanSettings SetQuiet(bool v) { Quiet = v; return this; }
    public OpenGrepScanSettings SetDisableVersionCheck(bool v) { DisableVersionCheck = v; return this; }
    public OpenGrepScanSettings SetWorkingDirectory(string? cwd) { WorkingDirectory = cwd; return this; }

    public CommandPlan ToCommandPlan()
    {
        if (Targets.Count == 0)
            throw new InvalidOperationException("OpenGrepScanSettings.Targets is empty (call AddTarget at least once).");

        var args = new List<string> { "scan" };

        foreach (var config in Configs)
        {
            args.Add("--config");
            args.Add(config);
        }

        if (Sarif) args.Add("--sarif");

        if (!string.IsNullOrEmpty(OutputFile))
        {
            args.Add("--output");
            args.Add(OutputFile!);
        }

        if (!string.IsNullOrEmpty(BaselineCommit))
        {
            args.Add($"--baseline-commit={BaselineCommit}");
        }

        if (SeverityThreshold is { } sev)
        {
            foreach (var level in SeveritiesAtOrAbove(sev))
                args.Add($"--severity={level}");
        }

        foreach (var exclude in Excludes)
        {
            args.Add($"--exclude={exclude}");
        }

        if (MaxTargetBytes is { } bytes)
        {
            args.Add($"--max-target-bytes={bytes.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
        }

        if (DisableVersionCheck) args.Add("--disable-version-check");

        if (Quiet) args.Add("--quiet");

        args.AddRange(Targets);

        var env = new Dictionary<string, string>(EnvironmentVariables);

        return new CommandPlan
        {
            Executable = "opengrep",
            Arguments = args,
            Environment = env,
            WorkingDirectory = WorkingDirectory,
        };
    }

    // --severity matches exactly, so a floor has to name every level it lets through.
    // Info is the lowest level: naming all three would let through less than no flag does,
    // because the flag cannot name LOW, MEDIUM, HIGH or CRITICAL.
    private static string[] SeveritiesAtOrAbove(OpenGrepSeverity s) => s switch
    {
        OpenGrepSeverity.Info => [],
        OpenGrepSeverity.Warning => ["WARNING", "ERROR"],
        OpenGrepSeverity.Error => ["ERROR"],
        _ => throw new ArgumentOutOfRangeException(nameof(s), s, "Unknown OpenGrep severity."),
    };
}
