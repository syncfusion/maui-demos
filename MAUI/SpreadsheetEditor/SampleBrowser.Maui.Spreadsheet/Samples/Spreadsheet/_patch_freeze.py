from pathlib import Path

p = Path(__file__).with_name("SpreadsheetWorkbooks.cs")
t = p.read_text(encoding="utf-8")
t = t.replace("Workbook(FreezePanes())", "Workbook(FreezePanesSheet())")
needle = "\t\tinternal static object FormulaReference()"
method = """\t\tinternal static object FreezePanesSheet()
\t\t{
\t\t\tvar s = new SheetBuilder("Freeze Panes") { ShowGridLines = true, FrozenRows = 4, FrozenColumns = 2 };
\t\t\tint[] widths = new int[14];
\t\t\twidths[0] = 180; widths[1] = 120;
\t\t\tfor (int i = 2; i < 14; i++) widths[i] = 110;
\t\t\ts.Widths(widths);
\t\t\tTitle(s, "FY26 Regional Ledger", "Rows 1-4 and columns A-B stay visible while you scroll.", 14);
\t\t\tstring[] months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
\t\t\ts.Set("A4", "Account", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
\t\t\ts.Set("B4", "Region", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
\t\t\tfor (int m = 0; m < 12; m++)
\t\t\t\ts.Set($"{ColName(2 + m)}4", months[m] + " FY26", St(bg: Navy, color: "#FFFFFF", bold: true, align: "right", border: Line));
\t\t\tstring[] accounts = ["Product revenue", "Services revenue", "Other income", "Cost of goods", "Payroll", "Marketing", "Facilities", "Travel", "Software", "Depreciation"];
\t\t\tstring[] regions = ["North America", "Europe", "Asia Pacific", "Latin America"];
\t\t\tvar rng = new Random(11);
\t\t\tfor (int i = 0; i < 24; i++)
\t\t\t{
\t\t\t\tint r = 5 + i;
\t\t\t\tstring bg = i % 2 == 0 ? "#FFFFFF" : Band;
\t\t\t\ts.Set($"A{r}", accounts[i % accounts.Length], St(bg: bg, border: Line));
\t\t\t\ts.Set($"B{r}", regions[i % regions.Length], St(bg: bg, border: Line));
\t\t\t\tfor (int m = 0; m < 12; m++)
\t\t\t\t\ts.Set($"{ColName(2 + m)}{r}", 120000 + rng.Next(480000), St(bg: bg, align: "right", border: Line), format: Accounting);
\t\t\t}
\t\t\treturn s.Build();
\t\t}

"""
if "FreezePanesSheet()" not in t:
    raise SystemExit("call site not updated")
if needle not in t:
    raise SystemExit("needle missing")
if "object FreezePanesSheet()" not in t:
    t = t.replace(needle, method + needle, 1)
p.write_text(t, encoding="utf-8")
print("ok", t.count("FreezePanesSheet"))
