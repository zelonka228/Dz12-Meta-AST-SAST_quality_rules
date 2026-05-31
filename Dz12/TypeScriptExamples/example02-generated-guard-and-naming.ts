type Severity = "ERROR" | "WARNING" | "INFO";
type Finding = { id: string; severity: Severity; message: string };

const source = `
// AUTO-GENERATED
// MANUAL_PATCH
class TicketRuntime {}
`;

const modelName = "OrderFlow";
const generatedClassName = "TicketRuntime";
const findings: Finding[] = [];

if (source.includes("MANUAL_PATCH")) {
    findings.push({
        id: "GEN002",
        severity: "ERROR",
        message: "Manual patch detected inside generated block",
    });
}

if (!generatedClassName.startsWith(modelName.replace("Flow", ""))) {
    findings.push({
        id: "NAM201",
        severity: "WARNING",
        message: "Generated class naming is inconsistent with model naming",
    });
}

for (const finding of findings) {
    console.log(`${finding.id} | ${finding.severity} | ${finding.message}`);
}

console.log(`Final: ${findings.some((f) => f.severity === "ERROR") ? "FAIL" : "WARN"}`);
