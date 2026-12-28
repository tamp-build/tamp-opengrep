namespace Tamp.OpenGrep;

/// <summary>
/// Severity floor for <see cref="OpenGrepScanSettings.SeverityThreshold"/>, lowest first.
/// Rules below the floor do not run. These are the three names <c>opengrep scan --severity</c>
/// accepts; see the property for what that means for rules that declare <c>LOW</c>,
/// <c>MEDIUM</c>, <c>HIGH</c> or <c>CRITICAL</c>.
/// </summary>
public enum OpenGrepSeverity
{
    Info,
    Warning,
    Error,
}
