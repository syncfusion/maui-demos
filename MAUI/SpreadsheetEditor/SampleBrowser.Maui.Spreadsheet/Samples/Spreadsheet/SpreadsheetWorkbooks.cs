using System.Text.Json;

namespace SampleBrowser.Maui.Spreadsheet.SfSpreadsheet
{
	/// <summary>Builds the EJ2 workbook JSON consumed by each sample page.</summary>
	internal static class SpreadsheetWorkbooks
	{
		private const string Navy = "#1F3A5F";
		private const string Blue = "#2F6FEB";
		private const string Soft = "#EAF1FB";
		private const string Band = "#F6F8FC";
		private const string Muted = "#5B6577";
		private const string Line = "1px solid #D0D7E2";
		private const string Currency = "$#,##0.00";
		private const string Accounting = "_($* #,##0_);_($* (#,##0);_($* \"-\"??_);_(@_)";
		private const string DateFormat = "dd-mmm-yyyy";

		internal static string SalesDashboardJson() => Workbook(SalesDashboard());
		internal static string PerformanceAnalysisJson() => Workbook(PerformanceAnalysis());
		internal static string EmployeeDataJson() => Workbook(EmployeeData(),
			new Dictionary<string, object?> { ["sheetIndex"] = 0, ["filterRange"] = "A4:H124" });
		internal static string ValidationDemoJson() => Workbook(ValidationDemo());
		internal static string FinancialReportJson() => Workbook(FinancialReport());
		internal static string FreezePanesJson() => Workbook(FreezePanesSheet());
		internal static string FormulaReferenceJson() => Workbook(FormulaReference());

		private static string Workbook(object sheet, Dictionary<string, object?>? filter = null)
		{
			var workbook = new Dictionary<string, object?>
			{
				["activeSheetIndex"] = 0,
				["sheets"] = new List<object> { sheet }
			};
			if (filter != null)
			{
				workbook["filterCollection"] = new List<object> { filter };
			}
			return JsonSerializer.Serialize(workbook);
		}

		// ---------- Sales Dashboard ----------
		internal static object SalesDashboard()
		{
			var s = new SheetBuilder("Sales Dashboard") { ShowGridLines = true };
			s.Widths(100, 130, 160, 70, 110, 130, 90, 120, 110, 100);
			Title(s, "Contoso Retail  |  FY26 Sales Dashboard", "Orders, regional mix and product performance  -  all figures in USD", 10);

			string[] kpiLabels = ["TOTAL REVENUE", "ORDERS", "AVG. ORDER VALUE", "AVG. DISCOUNT", "LARGEST ORDER"];
			string[] kpiFormulas = ["=SUM(F8:F87)", "=COUNTA(A8:A87)", "=AVERAGE(F8:F87)", "=AVERAGE(G8:G87)", "=MAX(F8:F87)"];
			string[] kpiFormats = ["$#,##0", "0", "$#,##0", "0.0%", "$#,##0"];
			string[] kpiCols = ["A", "C", "D", "F", "H"];
			int[] kpiSpan = [2, 1, 2, 2, 3];
			string[] kpiColor = [Blue, "#1E8E5A", "#7A4DD8", "#D9822B", Navy];
			s.Row(4, 22); s.Row(5, 40);
			for (int i = 0; i < kpiLabels.Length; i++)
			{
				s.Set(kpiCols[i] + "4", kpiLabels[i], St(bg: Soft, color: Muted, size: 9, bold: true, align: "left", valign: "middle", bl: $"4px solid {kpiColor[i]}"), colSpan: kpiSpan[i]);
				s.Set(kpiCols[i] + "5", null, St(bg: Soft, color: kpiColor[i], size: 20, bold: true, align: "left", valign: "middle", bl: $"4px solid {kpiColor[i]}"),
					formula: kpiFormulas[i], format: kpiFormats[i], colSpan: kpiSpan[i]);
			}

			Header(s, 7, ["Order ID", "Region", "Product", "Units", "Unit Price", "Revenue", "Discount", "Order Date", "Order Time", "Margin Chg."], 3);
			string[] regions = ["North America", "Europe", "Asia Pacific", "Latin America", "Middle East"];
			string[] products = ["Surface Laptop 5", "Ergonomic Chair Pro", "4K Monitor 32\"", "Wireless Headset", "Standing Desk", "Smart Projector"];
			double[] prices = [1299, 349.99, 599, 129.50, 749, 899];
			var rng = new Random(26);
			for (int i = 0; i < 80; i++)
			{
				int r = 8 + i;
				int p = i % products.Length;
				int units = 12 + rng.Next(200);
				double discount = (rng.Next(0, 16)) / 100.0;
				double margin = (rng.Next(-20, 90)) / 1000.0;
				var day = new DateTime(2026, 1, 6).AddDays(i * 3);
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", $"SO-{10400 + i}", St(bg: bg, bold: true, color: Blue, border: Line));
				s.Set($"B{r}", regions[i % regions.Length], St(bg: bg, border: Line));
				s.Set($"C{r}", products[p], St(bg: bg, border: Line));
				s.Set($"D{r}", units, St(bg: bg, align: "right", border: Line), format: "#,##0");
				s.Set($"E{r}", prices[p], St(bg: bg, align: "right", border: Line), format: Currency);
				s.Set($"F{r}", null, St(bg: bg, align: "right", bold: true, border: Line), formula: $"=D{r}*E{r}*(1-G{r})", format: Accounting);
				s.Set($"G{r}", discount, St(bg: bg, align: "right", border: Line), format: "0.0%");
				s.Set($"H{r}", Serial(day.Year, day.Month, day.Day), St(bg: bg, align: "right", border: Line), format: DateFormat);
				s.Set($"I{r}", (8 * 60 + rng.Next(540)) / 1440.0, St(bg: bg, align: "right", border: Line), format: "h:mm AM/PM");
				s.Set($"J{r}", margin, St(bg: bg, align: "right", border: Line), format: "+0.0%;[Red]-0.0%;0.0%");
			}
			var tot = St(bg: Soft, bold: true, color: Navy, align: "right", bt: "2px solid " + Navy, bb: "2px solid " + Navy);
			s.Set("A88", "Total", St(bg: Soft, bold: true, color: Navy, bt: "2px solid " + Navy, bb: "2px solid " + Navy));
			foreach (var c in new[] { "B", "C", "E", "G", "H", "I", "J" }) s.Set(c + "88", null, tot);
			s.Set("D88", null, tot, formula: "=SUM(D8:D87)", format: "#,##0");
			s.Set("F88", null, tot, formula: "=SUM(F8:F87)", format: Accounting);

			s.Set("A90", "Regional Sales", St(color: Navy, size: 13, bold: true));
			Header(s, 91, ["Region", "Orders", "Revenue", "Share of Total"], 1);
			for (int i = 0; i < regions.Length; i++)
			{
				int r = 92 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", regions[i], St(bg: bg, bold: true, border: Line));
				s.Set($"B{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=COUNTIF($B$8:$B$87,A{r})", format: "#,##0");
				s.Set($"C{r}", null, St(bg: bg, align: "right", bold: true, border: Line), formula: $"=SUMIF($B$8:$B$87,A{r},$F$8:$F$87)", format: Accounting);
				s.Set($"D{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=C{r}/$F$88", format: "0.0%");
			}

			s.Set("A99", "Product Performance", St(color: Navy, size: 13, bold: true));
			Header(s, 100, ["Product", "Units", "Revenue", "Avg. Discount"], 1);
			for (int i = 0; i < products.Length; i++)
			{
				int r = 101 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", products[i], St(bg: bg, border: Line));
				s.Set($"B{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=SUMIF($C$8:$C$87,A{r},$D$8:$D$87)", format: "#,##0");
				s.Set($"C{r}", null, St(bg: bg, align: "right", bold: true, border: Line), formula: $"=SUMIF($C$8:$C$87,A{r},$F$8:$F$87)", format: Accounting);
				s.Set($"D{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=AVERAGEIF($C$8:$C$87,A{r},$G$8:$G$87)", format: "0.0%");
			}
			return s.Build();
		}
		internal static object PerformanceAnalysis()
		{
			var s = new SheetBuilder("Performance Analysis") { ShowGridLines = true };
			s.Widths(150, 130, 120, 110, 120, 90, 100, 120, 100, 130);
			Title(s, "Sales Team Performance  |  FY26", "Each column uses a different conditional-formatting rule", 10);
			Header(s, 4, ["Sales Rep", "Region", "Revenue", "YoY Growth", "Quota Attain.", "Deals Won", "Win Rate", "Days to Close", "CSAT (1-5)", "Status"], 2);
			string[] first = ["Ava", "Liam", "Noah", "Mia", "Ethan", "Sofia", "Lucas", "Amelia", "Owen", "Isla", "Mason", "Chloe", "Leo", "Nora", "Hugo", "Priya", "Kai", "Elena", "Jonah", "Maya"];
			string[] last = ["Chen", "Patel", "Garcia", "Nguyen", "Kim", "Rossi", "Berg", "Singh", "Costa", "Walsh", "Ibrahim", "Sato", "Novak", "Diallo", "Moreau"];
			string[] regions = ["North America", "Europe", "Asia Pacific", "Latin America", "Middle East"];
			var rng = new Random(7);
			for (int i = 0; i < 80; i++)
			{
				int r = 5 + i;
				double revenue = 180000 + rng.Next(920000);
				double growth = (rng.Next(-18, 42)) / 100.0;
				double attain = (0.62 + rng.NextDouble() * 0.7);
				int deals = 8 + rng.Next(40);
				double win = 0.18 + rng.NextDouble() * 0.55;
				int days = 12 + rng.Next(50);
				double csat = Math.Round(2.4 + rng.NextDouble() * 2.6, 1);
				string status = attain >= 1 ? "On Target" : attain >= 0.85 ? "Watch" : "Below";
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", $"{first[i % first.Length]} {last[i % last.Length]}", St(bg: bg, border: Line));
				s.Set($"B{r}", regions[i % regions.Length], St(bg: bg, border: Line));
				s.Set($"C{r}", revenue, St(bg: bg, align: "right", border: Line), format: Accounting);
				s.Set($"D{r}", growth, St(bg: bg, align: "right", border: Line), format: "0.0%");
				s.Set($"E{r}", attain, St(bg: bg, align: "right", border: Line), format: "0.0%");
				s.Set($"F{r}", deals, St(bg: bg, align: "right", border: Line), format: "0");
				s.Set($"G{r}", win, St(bg: bg, align: "right", border: Line), format: "0.0%");
				s.Set($"H{r}", days, St(bg: bg, align: "right", border: Line), format: "0");
				s.Set($"I{r}", csat, St(bg: bg, align: "right", border: Line), format: "0.0");
				s.Set($"J{r}", status, St(bg: bg, bold: true, border: Line));
			}
			s.Conditional("C5:C84", "DataBar", "Blue");
			s.Conditional("D5:D84", "ThreeArrows");
			s.Conditional("E5:E84", "RYGColorScale");
			s.Conditional("F5:F84", "Top10Items", "Green", "3");
			s.Conditional("G5:G84", "AboveAverage", "Green");
			s.Conditional("H5:H84", "GreaterThan", "Red", "45");
			s.Conditional("I5:I84", "ThreeSymbols");
			s.Conditional("J5:J84", "ContainsText", "Green", "On Target");
			return s.Build();
		}

		internal static object EmployeeData()
		{
			var s = new SheetBuilder("Employee Data");
			s.Widths(120, 180, 110, 150, 130, 120, 140, 90);
			Title(s, "Contoso Employee Directory", "Filter any column. Headcount and average salary use SUBTOTAL so they follow the filter.", 8);
			s.Set("A3", "Headcount", St(color: Muted, bold: true));
			s.Set("B3", null, St(color: Blue, bold: true), formula: "=SUBTOTAL(103,A5:A124)", format: "0");
			s.Set("C3", "Average salary", St(color: Muted, bold: true));
			s.Set("D3", null, St(color: Blue, bold: true), formula: "=SUBTOTAL(101,F5:F124)", format: Currency);
			Header(s, 4, ["Employee ID", "Employee Name", "Gender", "Department", "Date of Joining", "Salary", "City", "Rating"], 4);
			string[] first = ["Ailsun", "Aloysius", "Bruce", "Helene", "Justus", "Valerye", "Priya", "Noah", "Sofia", "Kenji", "Amelia", "Omar", "Chloe", "Liam", "Nora", "Hugo", "Mei", "Diego", "Isla", "Jonah"];
			string[] last = ["Porker", "Blunden", "Pook", "Borsay", "Eilert", "Russell", "Nair", "Berg", "Costa", "Sato", "Walsh", "Ibrahim", "Moreau", "Patel", "Novak", "Diallo", "Kim", "Garcia", "Singh", "Rossi"];
			string[] gender = ["Female", "Male"];
			string[] dept = ["Services", "Engineering", "Sales", "Finance", "Marketing", "Operations", "Support"];
			string[] city = ["Mayisyan", "ItalÃ³", "Drawsko", "Chengkan", "Kitamilo", "Pichilemu", "Seattle", "Dublin", "Singapore", "Austin", "Lisbon", "Osaka"];
			var rng = new Random(11);
			for (int i = 0; i < 120; i++)
			{
				int r = 5 + i;
				var joined = new DateTime(2010, 1, 1).AddDays(rng.Next(5000));
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", 5000000 + rng.Next(4000000), St(bg: bg, border: Line), format: "0");
				s.Set($"B{r}", $"{first[i % first.Length]} {last[(i * 3) % last.Length]}", St(bg: bg, border: Line));
				s.Set($"C{r}", gender[i % 2], St(bg: bg, border: Line));
				s.Set($"D{r}", dept[i % dept.Length], St(bg: bg, border: Line));
				s.Set($"E{r}", Serial(joined.Year, joined.Month, joined.Day), St(bg: bg, align: "right", border: Line), format: "mm/dd/yyyy");
				s.Set($"F{r}", 42000 + rng.Next(90000), St(bg: bg, align: "right", border: Line), format: Currency);
				s.Set($"G{r}", city[i % city.Length], St(bg: bg, border: Line));
				s.Set($"H{r}", 1 + rng.Next(5), St(bg: bg, align: "center", border: Line), format: "0");
			}
			return s.Build();
		}

		internal static object ValidationDemo()
		{
			var s = new SheetBuilder("Validation Demo") { ShowGridLines = true };
			s.Widths(160, 180, 140, 140, 130, 160, 140);
			Title(s, "Order Entry  |  Data Validation", "Yellow cells are inputs. Each column enforces a rule; invalid entries are rejected.", 7);
			Header(s, 4, ["Order", "Product", "Quantity", "Discount", "Ship Date", "PO Number", "Priority"], 0);
			var list = Rule("List", "Between", "Laptop,Monitor,Chair,Desk,Headset,Projector");
			var qty = Rule("WholeNumber", "Between", "1", "500");
			var disc = Rule("Decimal", "Between", "0", "0.25");
			var date = Rule("Date", "Between", "1/1/2026", "12/31/2026");
			var text = Rule("TextLength", "Between", "6", "10");
			var pri = Rule("List", "Between", "Low,Normal,High,Urgent");
			var rng = new Random(3);
			string[] products = ["Laptop", "Monitor", "Chair", "Desk", "Headset", "Projector"];
			string[] prios = ["Low", "Normal", "High", "Urgent"];
			for (int i = 0; i < 40; i++)
			{
				int r = 5 + i;
				var day = new DateTime(2026, 1, 8).AddDays(rng.Next(300));
				string bg = "#FFF8D6";
				s.Set($"A{r}", $"OE-{3000 + i}", St(bg: "#FFFFFF", bold: true, color: Blue, border: Line));
				s.Set($"B{r}", products[i % products.Length], St(bg: bg, border: Line), validation: list);
				s.Set($"C{r}", 1 + rng.Next(80), St(bg: bg, align: "right", border: Line), format: "0", validation: qty);
				s.Set($"D{r}", rng.Next(0, 20) / 100.0, St(bg: bg, align: "right", border: Line), format: "0%", validation: disc);
				s.Set($"E{r}", Serial(day.Year, day.Month, day.Day), St(bg: bg, align: "right", border: Line), format: DateFormat, validation: date);
				s.Set($"F{r}", $"PO{100000 + rng.Next(900000)}", St(bg: bg, border: Line), validation: text);
				s.Set($"G{r}", prios[i % prios.Length], St(bg: bg, border: Line), validation: pri);
			}
			s.Set("A47", "Rules: Product and Priority are lists. Quantity is a whole number 1-500. Discount is 0-25%. Ship Date must fall in 2026. PO Number must be 6-10 characters.",
				St(bg: "#FFF8E1", color: "#7A5B00", italic: true, size: 10, valign: "middle"), wrap: true, colSpan: 7);
			s.Row(47, 36);
			return s.Build();
		}

		internal static object FinancialReport()
		{
			var s = new SheetBuilder("Financial Report") { ShowGridLines = true, Protected = true };
			int[] widths = new int[14];
			widths[0] = 180; widths[1] = 120;
			for (int i = 2; i < 14; i++) widths[i] = 100;
			s.Widths(widths);
			Title(s, "FY26 Income Statement", "The sheet is protected. Only the yellow Forecast Adj % cells are unlocked.", 14);
			string[] months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
			s.Set("A4", "Line", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
			s.Set("B4", "Category", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
			for (int m = 0; m < 12; m++)
				s.Set($"{ColName(2 + m)}4", months[m] + " FY26", St(bg: Navy, color: "#FFFFFF", bold: true, align: "right", border: Line));
			string[] lines = ["Product revenue", "Services revenue", "Other income", "Cost of goods", "Payroll", "Marketing", "Facilities", "Travel", "Software", "Depreciation"];
			string[] cats = ["Revenue", "Revenue", "Revenue", "Expense", "Expense", "Expense", "Expense", "Expense", "Expense", "Expense"];
			var rng = new Random(19);
			var locked = St(border: Line, align: "right");
			for (int i = 0; i < lines.Length; i++)
			{
				int r = 5 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", lines[i], St(bg: bg, border: Line), locked: true);
				s.Set($"B{r}", cats[i], St(bg: bg, border: Line), locked: true);
				for (int m = 0; m < 12; m++)
				{
					double v = (cats[i] == "Revenue" ? 800000 : 180000) + rng.Next(400000);
					if (cats[i] == "Expense") v = -v;
					s.Set($"{ColName(2 + m)}{r}", v, St(bg: bg, align: "right", border: Line), format: Accounting, locked: true);
				}
			}
			s.Set("A16", "Forecast Adj %", St(bg: "#FFF8D6", bold: true, border: Line), locked: true);
			s.Set("B16", "Input", St(bg: "#FFF8D6", border: Line), locked: true);
			for (int m = 0; m < 12; m++)
				s.Set($"{ColName(2 + m)}16", 0.02 + (m % 4) * 0.005, St(bg: "#FFF8D6", align: "right", border: Line), format: "0.0%", locked: false);
			s.Set("A17", "Adjusted total", St(bg: Soft, bold: true, color: Navy, border: Line), locked: true);
			s.Set("B17", null, St(bg: Soft, border: Line), locked: true);
			for (int m = 0; m < 12; m++)
			{
				string c = ColName(2 + m);
				s.Set($"{c}17", null, St(bg: Soft, bold: true, align: "right", border: Line), formula: $"=SUM({c}5:{c}14)*(1+{c}16)", format: Accounting, locked: true);
			}
			s.Set("A19", "Quarterly breakdown", St(color: Navy, size: 13, bold: true));
			Header(s, 20, ["Quarter", "Revenue", "Expense", "Adjusted profit"], 1);
			string[] q = ["Q1", "Q2", "Q3", "Q4"];
			string[] ranges = ["C5:E7", "F5:H7", "I5:K7", "L5:N7"];
			string[] exp = ["C8:E14", "F8:H14", "I8:K14", "L8:N14"];
			string[] adj = ["C17:E17", "F17:H17", "I17:K17", "L17:N17"];
			for (int i = 0; i < 4; i++)
			{
				int r = 21 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", q[i], St(bg: bg, bold: true, border: Line), locked: true);
				s.Set($"B{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=SUM({ranges[i]})", format: Accounting, locked: true);
				s.Set($"C{r}", null, St(bg: bg, align: "right", border: Line), formula: $"=SUM({exp[i]})", format: Accounting, locked: true);
				s.Set($"D{r}", null, St(bg: bg, align: "right", bold: true, border: Line), formula: $"=SUM({adj[i]})", format: Accounting, locked: true);
			}
			return s.Build(new Dictionary<string, object?> { ["selectLockedCells"] = true, ["selectUnLockedCells"] = true });
		}

		internal static object FreezePanesSheet()
		{
			var s = new SheetBuilder("Freeze Panes") { ShowGridLines = true, FrozenRows = 4, FrozenColumns = 2 };
			int[] widths = new int[14];
			widths[0] = 180; widths[1] = 120;
			for (int i = 2; i < 14; i++) widths[i] = 110;
			s.Widths(widths);
			Title(s, "FY26 Regional Ledger", "Rows 1-4 and columns A-B stay visible while you scroll.", 14);
			string[] months = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
			s.Set("A4", "Account", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
			s.Set("B4", "Region", St(bg: Navy, color: "#FFFFFF", bold: true, border: Line));
			for (int m = 0; m < 12; m++)
				s.Set($"{ColName(2 + m)}4", months[m] + " FY26", St(bg: Navy, color: "#FFFFFF", bold: true, align: "right", border: Line));
			string[] accounts = ["Product revenue", "Services revenue", "Other income", "Cost of goods", "Payroll", "Marketing", "Facilities", "Travel", "Software", "Depreciation"];
			string[] regions = ["North America", "Europe", "Asia Pacific", "Latin America"];
			var rng = new Random(11);
			for (int i = 0; i < 24; i++)
			{
				int r = 5 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", accounts[i % accounts.Length], St(bg: bg, border: Line));
				s.Set($"B{r}", regions[i % regions.Length], St(bg: bg, border: Line));
				for (int m = 0; m < 12; m++)
					s.Set($"{ColName(2 + m)}{r}", 120000 + rng.Next(480000), St(bg: bg, align: "right", border: Line), format: Accounting);
			}
			return s.Build();
		}

		internal static object FormulaReference()
		{
			var s = new SheetBuilder("Formula Reference") { ShowGridLines = true };
			s.Widths(150, 130, 120, 120, 120, 40, 110, 280, 140, 220);
			Title(s, "Formula Reference", "Change a revenue or target value. Every result on the right recalculates.", 10);
			Header(s, 4, ["Rep", "Region", "Revenue", "Target", "Status"], 2);
			string[] reps = ["Ava Chen", "Liam Patel", "Noah Garcia", "Mia Nguyen", "Ethan Kim", "Sofia Rossi", "Lucas Berg", "Amelia Singh", "Owen Costa", "Isla Walsh", "Mason Ibrahim", "Chloe Sato"];
			string[] regions = ["North", "East", "West", "South"];
			var rng = new Random(4);
			for (int i = 0; i < 40; i++)
			{
				int r = 5 + i;
				double revenue = 80000 + rng.Next(160000);
				double target = 100000 + rng.Next(80000);
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"A{r}", reps[i % reps.Length] + (i >= reps.Length ? " " + (i / reps.Length + 1) : ""), St(bg: bg, border: Line));
				s.Set($"B{r}", regions[i % regions.Length], St(bg: bg, border: Line));
				s.Set($"C{r}", revenue, St(bg: bg, align: "right", border: Line), format: Accounting);
				s.Set($"D{r}", target, St(bg: bg, align: "right", border: Line), format: Accounting);
				s.Set($"E{r}", null, St(bg: bg, bold: true, border: Line), formula: $"=IF(C{r}>=D{r},\"On Target\",\"Below\")");
			}
			(string fn, string text, string formula, string format, string note)[] refs =
			[
				("SUM", "SUM(C5:C44)", "=SUM(C5:C44)", "$#,##0", "Adds all revenue values"),
				("AVERAGE", "AVERAGE(C5:C44)", "=AVERAGE(C5:C44)", "$#,##0", "Mean revenue per rep"),
				("MIN", "MIN(C5:C44)", "=MIN(C5:C44)", "$#,##0", "Lowest revenue"),
				("MAX", "MAX(C5:C44)", "=MAX(C5:C44)", "$#,##0", "Highest revenue"),
				("COUNT", "COUNT(C5:C44)", "=COUNT(C5:C44)", "0", "Counts numeric cells"),
				("IF", "IF(SUM(C5:C44)>=SUM(D5:D44),...)", "=IF(SUM(C5:C44)>=SUM(D5:D44),\"Team target met\",\"Team target missed\")", "General", "Returns text based on a test"),
				("COUNTIF", "COUNTIF(E5:E44,\"On Target\")", "=COUNTIF(E5:E44,\"On Target\")", "0", "Counts reps on target"),
				("SUMIF", "SUMIF(E5:E44,\"On Target\",C5:C44)", "=SUMIF(E5:E44,\"On Target\",C5:C44)", "$#,##0", "Revenue of reps on target"),
				("AVERAGEIF", "AVERAGEIF(B5:B44,\"North\",C5:C44)", "=AVERAGEIF(B5:B44,\"North\",C5:C44)", "$#,##0", "Average North revenue"),
				("COUNTIFS", "COUNTIFS(B5:B44,\"East\",E5:E44,\"On Target\")", "=COUNTIFS(B5:B44,\"East\",E5:E44,\"On Target\")", "0", "East reps on target")
			];
			Header(s, 4, ["Function", "Expression", "Result", "What it does"], 2, 6);
			for (int i = 0; i < refs.Length; i++)
			{
				int r = 5 + i;
				string bg = i % 2 == 0 ? "#FFFFFF" : Band;
				s.Set($"G{r}", refs[i].fn, St(bg: bg, bold: true, color: Blue, border: Line));
				s.Set($"H{r}", refs[i].text, St(bg: bg, font: "Consolas", size: 10, color: Muted, border: Line));
				s.Set($"I{r}", null, St(bg: bg, bold: true, color: Navy, align: "right", border: Line), formula: refs[i].formula, format: refs[i].format);
				s.Set($"J{r}", refs[i].note, St(bg: bg, color: Muted, border: Line));
			}
			return s.Build();
		}

		private static void Title(SheetBuilder s, string title, string subtitle, int span)
		{
			s.Row(1, 36); s.Row(2, 22);
			s.Set("A1", title, St(bg: Navy, color: "#FFFFFF", size: 20, bold: true, valign: "middle", font: "Segoe UI"), colSpan: span);
			s.Set("A2", subtitle, St(color: Muted, italic: true, size: 10, valign: "middle"), colSpan: span);
		}

		private static void Header(SheetBuilder s, int row, string[] heads, int rightFrom, int startCol = 0)
		{
			s.Row(row, 26);
			for (int i = 0; i < heads.Length; i++)
				s.Set($"{ColName(startCol + i)}{row}", heads[i], St(bg: Navy, color: "#FFFFFF", bold: true, align: i >= rightFrom ? "right" : "left", valign: "middle", border: Line));
		}

		private static Dictionary<string, object?> Rule(string type, string op, string v1, string? v2 = null) =>
			new() { ["type"] = type, ["operator"] = op, ["value1"] = v1, ["value2"] = v2 ?? "0", ["ignoreBlank"] = true, ["inCellDropDown"] = true };

		private static double Serial(int y, int m, int d) => (new DateTime(y, m, d) - new DateTime(1899, 12, 30)).TotalDays;

		internal static string ColName(int index)
		{
			string name = string.Empty;
			for (int n = index + 1; n > 0; n = (n - 1) / 26)
				name = (char)('A' + (n - 1) % 26) + name;
			return name;
		}

		private static Dictionary<string, object?> St(string? bg = null, string? color = null, int? size = null, bool bold = false, bool italic = false,
			bool underline = false, string? font = null, string? align = null, string? valign = null, string? border = null,
			string? bt = null, string? bb = null, string? bl = null, string? br = null)
		{
			var d = new Dictionary<string, object?>();
			if (bg != null) d["backgroundColor"] = bg;
			if (color != null) d["color"] = color;
			if (size != null) d["fontSize"] = size + "pt";
			if (bold) d["fontWeight"] = "bold";
			if (italic) d["fontStyle"] = "italic";
			if (underline) d["textDecoration"] = "underline";
			if (font != null) d["fontFamily"] = font;
			if (align != null) d["textAlign"] = align;
			if (valign != null) d["verticalAlign"] = valign;
			if (border != null) { d["borderTop"] = border; d["borderBottom"] = border; d["borderLeft"] = border; d["borderRight"] = border; }
			if (bt != null) d["borderTop"] = bt;
			if (bb != null) d["borderBottom"] = bb;
			if (bl != null) d["borderLeft"] = bl;
			if (br != null) d["borderRight"] = br;
			return d;
		}

		private sealed class SheetBuilder(string name)
		{
			private readonly SortedDictionary<int, SortedDictionary<int, Dictionary<string, object?>>> _rows = [];
			private readonly Dictionary<int, int> _heights = [];
			private readonly List<object> _formats = [];
			private int[] _widths = [];
			public bool ShowGridLines { get; init; } = true;
			public int FrozenRows { get; init; }
			public int FrozenColumns { get; init; }
			public bool Protected { get; init; }

			public void Widths(params int[] widths) => _widths = widths;
			public void Row(int row, int height) => _heights[row - 1] = height;

			public void Conditional(string range, string type, string? color = null, string? value = null)
			{
				var rule = new Dictionary<string, object?> { ["type"] = type, ["range"] = range };
				if (color != null) rule["cFColor"] = color;
				if (value != null) rule["value"] = value;
				_formats.Add(rule);
			}

			public void Set(string address, object? value, Dictionary<string, object?>? style = null, string? formula = null, string? format = null,
				int colSpan = 1, int rowSpan = 1, bool wrap = false, bool? locked = null, Dictionary<string, object?>? validation = null)
			{
				int i = 0, col = 0;
				while (char.IsLetter(address[i])) col = col * 26 + (char.ToUpperInvariant(address[i++]) - 'A' + 1);
				int row = int.Parse(address[i..]) - 1; col--;
				var cell = new Dictionary<string, object?> { ["index"] = col };
				if (formula != null) cell["formula"] = formula; else if (value != null) cell["value"] = value;
				if (style != null) cell["style"] = style;
				if (format != null) cell["format"] = format;
				if (colSpan > 1) cell["colSpan"] = colSpan;
				if (rowSpan > 1) cell["rowSpan"] = rowSpan;
				if (wrap) cell["wrap"] = true;
				if (locked != null) cell["isLocked"] = locked;
				if (validation != null) cell["validation"] = validation;
				if (!_rows.TryGetValue(row, out var cells)) _rows[row] = cells = [];
				cells[col] = cell;
			}

			public object Build(Dictionary<string, object?>? protect = null)
			{
				foreach (int r in _heights.Keys) if (!_rows.ContainsKey(r)) _rows[r] = [];
				var rows = _rows.Select(kv =>
				{
					var row = new Dictionary<string, object?> { ["index"] = kv.Key, ["cells"] = kv.Value.Values.ToList() };
					if (_heights.TryGetValue(kv.Key, out int h)) { row["height"] = h; row["customHeight"] = true; }
					return row;
				}).ToList();
				var sheet = new Dictionary<string, object?>
				{
					["name"] = name,
					["showGridLines"] = ShowGridLines,
					["rows"] = rows,
					["columns"] = _widths.Select((w, i) => new Dictionary<string, object?> { ["index"] = i, ["width"] = w }).ToList()
				};
				if (_formats.Count > 0) sheet["conditionalFormats"] = _formats;
				if (FrozenRows > 0) sheet["frozenRows"] = FrozenRows;
				if (FrozenColumns > 0) sheet["frozenColumns"] = FrozenColumns;
				if (Protected) { sheet["isProtected"] = true; if (protect != null) sheet["protectSettings"] = protect; }
				return sheet;
			}
		}
	}
}
