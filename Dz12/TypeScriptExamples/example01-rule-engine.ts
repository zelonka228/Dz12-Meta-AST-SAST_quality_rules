type Severity = "ERROR" | "WARNING" | "INFO";
type Finding = { ruleId: string; severity: Severity; message: string };
type Rule = (source: string) => Finding[];

const ruleMissingMarker: Rule = (source) =>
    source.includes("AUTO-GENERATED")
        ? []
        : [{ ruleId: "GEN001", severity: "ERROR", message: "Generated marker missing" }];

const ruleTodoInRuntime: Rule = (source) =>
    source.includes("TODO")
        ? [{ ruleId: "QLT101", severity: "WARNING", message: "TODO found in runtime code" }]
        : [];

const source = "// runtime code\n// TODO: cleanup";
const rules: Rule[] = [ruleMissingMarker, ruleTodoInRuntime];
const findings = rules.flatMap((rule) => rule(source));

const decision = findings.some((f) => f.severity === "ERROR")
    ? "FAIL"
    : findings.some((f) => f.severity === "WARNING")
        ? "WARN"
        : "PASS";

console.log(findings);
console.log(`Decision: ${decision}`);
