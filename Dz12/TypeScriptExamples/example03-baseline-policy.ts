type Severity = "ERROR" | "WARNING" | "INFO";
type Finding = { ruleId: string; severity: Severity; message: string };

const findings: Finding[] = [
    { ruleId: "GEN001", severity: "ERROR", message: "Generated marker missing" },
    { ruleId: "GEN002", severity: "ERROR", message: "Manual patch detected inside generated block" },
];

const baseline = new Set<string>(["GEN001"]);
const newFindings = findings.filter((finding) => !baseline.has(finding.ruleId));

const decision = newFindings.some((f) => f.severity === "ERROR")
    ? "FAIL"
    : newFindings.some((f) => f.severity === "WARNING")
        ? "WARN"
        : "PASS";

console.log(`Decision: ${decision}`);

if (decision === "FAIL") {
    console.log("Reason: new critical finding exists outside baseline.");
}
