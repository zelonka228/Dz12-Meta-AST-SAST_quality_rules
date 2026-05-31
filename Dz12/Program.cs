using System.Text.Json;

RunGeneratedGuardExample();
RunScoringExample();
RunContractTraceExample();

static void RunGeneratedGuardExample()
{
    Console.WriteLine("C# Example 01: generated-zone guard");

    var samples = new Dictionary<string, string>
    {
        ["clean_sample.cs"] = """
            // AUTO-GENERATED
            // DO NOT EDIT
            public static class OrderFlowRuntime
            {
                // <generated-start>
                public static string Next(string state, string evt)
                    => $"{state}:{evt}";
                // <generated-end>
            }
            """,
        ["patched_sample.cs"] = """
            // AUTO-GENERATED
            // DO NOT EDIT
            public static class OrderFlowRuntime
            {
                // <generated-start>
                public static string Next(string state, string evt)
                {
                    // MANUAL_HOTFIX
                    return $"{state}:{evt}:patched";
                }
                // <generated-end>
            }
            """
    };

    foreach (var sample in samples)
    {
        var findings = CheckGeneratedFile(sample.Value);
        PrintFindings(sample.Key, findings);
        Console.WriteLine($"{sample.Key} -> Result: {GetSimpleDecision(findings)}");
    }

    Console.WriteLine();
}

static List<Finding> CheckGeneratedFile(string text)
{
    var findings = new List<Finding>();

    if (!text.Contains("AUTO-GENERATED") || !text.Contains("DO NOT EDIT"))
    {
        findings.Add(new Finding("GEN001", "ERROR", "Missing generated markers."));
    }

    if (text.Contains("MANUAL_HOTFIX"))
    {
        findings.Add(new Finding("GEN002", "ERROR", "Manual patch detected in generated region."));
    }

    return findings;
}

static void RunScoringExample()
{
    Console.WriteLine("C# Example 02: severity scoring");

    var source = """
        // AUTO-GENERATED
        public static class RuntimeProcessor
        {
            // TODO: replace temporary runtime logic
            public static string Process(string value) => value;
        }
        """;

    var findings = CheckRuntimeQuality(source);
    PrintFindings("runtime_sample.cs", findings);

    var score = findings.Sum(GetScore);
    var decision = score switch
    {
        0 => "PASS",
        < 100 => "WARN",
        _ => "FAIL"
    };

    Console.WriteLine($"Total risk score: {score}");
    Console.WriteLine($"Decision: {decision}");
    Console.WriteLine();
}

static List<Finding> CheckRuntimeQuality(string source)
{
    var findings = new List<Finding>();

    if (!source.Contains("AUTO-GENERATED"))
    {
        findings.Add(new Finding("GEN001", "ERROR", "Generated marker missing"));
    }

    if (source.Contains("TODO"))
    {
        findings.Add(new Finding("QLT101", "WARNING", "TODO found in runtime code"));
    }

    if (!source.Contains("RuntimeProcessor"))
    {
        findings.Add(new Finding("NAM201", "ERROR", "Runtime class name mismatch"));
    }

    return findings;
}

static void RunContractTraceExample()
{
    Console.WriteLine("C# Example 03: contract-to-code trace");

    var modelJson = """
        {
            "name": "TicketEscalationFlow",
            "version": "2.1.0"
        }
        """;

    var generatedHeader = "// GENERATED_FROM: TicketEscalationFlow@2.0.0";
    var model = JsonSerializer.Deserialize<ModelMetadata>(
        modelJson,
        new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidOperationException("Model metadata is empty.");

    var expected = $"{model.Name}@{model.Version}";
    var actual = generatedHeader.Replace("// GENERATED_FROM: ", "").Trim();

    Console.WriteLine($"Expected: {expected}");
    Console.WriteLine($"Actual:   {actual}");

    if (!string.Equals(expected, actual, StringComparison.Ordinal))
    {
        Console.WriteLine("Finding: TRC301|ERROR|Generated header does not match model metadata.");
        Console.WriteLine("Decision: FAIL");
    }
    else
    {
        Console.WriteLine("Decision: PASS");
    }
}

static void PrintFindings(string fileName, List<Finding> findings)
{
    foreach (var finding in findings)
    {
        Console.WriteLine($"{fileName} -> Finding: {finding.RuleId}|{finding.Severity}|{finding.Message}");
    }
}

static string GetSimpleDecision(List<Finding> findings)
{
    if (findings.Any(f => f.Severity == "ERROR"))
    {
        return "FAIL";
    }

    return findings.Any(f => f.Severity == "WARNING") ? "WARN" : "PASS";
}

static int GetScore(Finding finding) => finding.Severity switch
{
    "ERROR" => 100,
    "WARNING" => 20,
    _ => 0
};

record Finding(string RuleId, string Severity, string Message);

record ModelMetadata(string Name, string Version);
