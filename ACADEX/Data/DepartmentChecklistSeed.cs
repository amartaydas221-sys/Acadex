using AcadexMvc.Models;

namespace AcadexMvc.Data;

/// <summary>
/// Provides per-department graduation readiness checklist items across all 9 departments.
/// </summary>
public static class DepartmentChecklistSeed
{
    public static List<(string Code, string Name)> DepartmentCatalog { get; } =
    [
        ("CSE",   "Computer Science and Engineering"),
        ("EEE",   "Electrical and Electronic Engineering"),
        ("IPE",   "Industrial and Production Engineering"),
        ("BBA",   "Business Administration"),
        ("MMC",   "Media and Mass Communication"),
        ("ENG",   "English"),
        ("ARCH",  "Architecture"),
        ("LLB",   "Law (LLB)"),
        ("PHARM", "Pharmacy")
    ];

    public static List<ChecklistItem> GetAllDefaultChecklistItems()
    {
        var items = new List<ChecklistItem>();
        int id = 1;

        void Add(string dept, string cat, string title, bool done, int order)
        {
            items.Add(new ChecklistItem
            {
                Id = id++,
                StudentId = 1,
                DepartmentCode = dept,
                Category = cat,
                Title = title,
                IsCompleted = done,
                DisplayOrder = order
            });
        }

        // 1. CSE
        Add("CSE", "Programming & Problem-Solving", "Strong knowledge of one primary programming language (C++/C#/Python)", true, 1);
        Add("CSE", "Programming & Problem-Solving", "150-250 quality DSA problems solved", false, 2);
        Add("CSE", "Programming & Problem-Solving", "Participated in coding contests", true, 3);
        Add("CSE", "Programming & Problem-Solving", "Good understanding of OOP and algorithms", true, 4);
        Add("CSE", "Software Development", "3-4 complete documented projects on GitHub", false, 5);
        Add("CSE", "Software Development", "Database design, normalization, and advanced SQL", true, 6);
        Add("CSE", "Software Development", "REST API development and authentication", false, 7);
        Add("CSE", "Software Development", "Git, deployment, unit/integration testing, and Docker basics", false, 8);
        Add("CSE", "AI & Data Skills", "Python, NumPy, and Pandas workflows", true, 9);
        Add("CSE", "AI & Data Skills", "At least 2 practical ML or data science projects", false, 10);
        Add("CSE", "AI & Data Skills", "One specialization project in NLP or Computer Vision", false, 11);
        Add("CSE", "Professional Development", "Professional CV, LinkedIn, internship, or research paper", true, 12);

        // 2. EEE
        Add("EEE", "Circuits & Electronics", "DC/AC analysis, Kirchhoff's laws, and supervised multimeter/oscilloscope practice", true, 1);
        Add("EEE", "Circuits & Electronics", "Designed and simulated circuits in LTspice, Multisim, or Proteus", true, 2);
        Add("EEE", "Circuits & Electronics", "Designed a small PCB layout in KiCad or EasyEDA", false, 3);
        Add("EEE", "Digital Logic & Embedded", "Implemented combinational/sequential logic or HDL in Logisim/Vivado", true, 4);
        Add("EEE", "Digital Logic & Embedded", "Built microcontroller projects using Arduino/ESP32 and sensors", false, 5);
        Add("EEE", "Digital Logic & Embedded", "Practiced interrupts, ADC, PWM, and serial communication in embedded C/C++", false, 6);
        Add("EEE", "Power, Machines & Control", "Analyzed transformers/motors and PID control in MATLAB/Simulink", false, 7);
        Add("EEE", "Power, Machines & Control", "Completed power-factor, load-flow, or renewable solar sizing study", false, 8);
        Add("EEE", "Safety & Portfolio", "Strictly followed lab safety & qualified supervision on all high-voltage work", true, 9);
        Add("EEE", "Safety & Portfolio", "Compiled simulations, PCB files, firmware code, and lab reports into a portfolio", false, 10);

        // 3. IPE
        Add("IPE", "CAD & Manufacturing", "Created 2D/3D engineering drawings and assemblies in AutoCAD or SolidWorks", true, 1);
        Add("IPE", "CAD & Manufacturing", "Prepared a process plan and machining-cost/time comparison", false, 2);
        Add("IPE", "CAD & Manufacturing", "Completed material comparison and basic stress/redesign study", false, 3);
        Add("IPE", "Operations & Planning", "Built an LP/routing/inventory optimization model in Excel Solver or Python PuLP", true, 4);
        Add("IPE", "Operations & Planning", "Built a production schedule, MRP, or assembly-line balancing study", false, 5);
        Add("IPE", "Quality & Supply Chain", "Analyzed defects with control charts, Pareto, FMEA, or DMAIC case study", false, 6);
        Add("IPE", "Quality & Supply Chain", "Built a supplier scorecard, warehouse layout, or demand dashboard in Power BI", false, 7);
        Add("IPE", "Industry 4.0 & Portfolio", "Built a discrete-event queue simulation (SimPy/Arena) or downtime dashboard", false, 8);
        Add("IPE", "Industry 4.0 & Portfolio", "Documented ergonomics/work-study report and industrial visit learnings", true, 9);

        // 4. BBA
        Add("BBA", "Accounting & Finance", "Prepared sample income statement, balance sheet, and cash flow statements", true, 1);
        Add("BBA", "Accounting & Finance", "Built a break-even calculator and product-costing workbook in Excel", true, 2);
        Add("BBA", "Accounting & Finance", "Evaluated a project using NPV, IRR, and financial ratios", false, 3);
        Add("BBA", "Marketing & Strategy", "Created a marketing plan, customer persona, and competitor analysis", true, 4);
        Add("BBA", "Marketing & Strategy", "Drafted a Business Model Canvas, SWOT/PESTLE, and pitch deck", false, 5);
        Add("BBA", "Analytics & Economics", "Analyzed survey/sales data using Excel, SPSS, or Power BI KPI dashboards", false, 6);
        Add("BBA", "Analytics & Economics", "Prepared an industry/inflation trend report using World Bank/official data", false, 7);
        Add("BBA", "Career & Management", "Completed HR recruitment plan, supply-chain map, or case-competition presentation", false, 8);
        Add("BBA", "Career & Management", "Updated CV, LinkedIn, and internship/company case portfolio", true, 9);

        // 5. MMC
        Add("MMC", "Writing & Ethics", "Written campus news reports, interviews, and fact-checked features", true, 1);
        Add("MMC", "Writing & Ethics", "Analyzed a media ethics/privacy case and built a brand-copy portfolio", true, 2);
        Add("MMC", "Photo, Video & Audio", "Produced a photo essay using Lightroom, Darktable, or GIMP", false, 3);
        Add("MMC", "Photo, Video & Audio", "Shot and edited a short documentary or news package in DaVinci/Premiere", false, 4);
        Add("MMC", "Photo, Video & Audio", "Recorded and edited a podcast episode or radio feature in Audacity", false, 5);
        Add("MMC", "PR, Digital & Data", "Designed a PR campaign, press kit, or crisis-response plan", false, 6);
        Add("MMC", "PR, Digital & Data", "Published a digital news page, newsletter, or Datawrapper/Flourish data story", false, 7);
        Add("MMC", "Portfolio & Showreel", "Compiled published articles, showreel, and campaign plans into a media portfolio", false, 8);

        // 6. ENG (English)
        Add("ENG", "Academic Writing & Linguistics", "Compiled an essay, proposal, and revised-draft portfolio with Zotero citations", true, 1);
        Add("ENG", "Academic Writing & Linguistics", "Completed a corpus-based word study or language analysis using AntConc/Praat", false, 2);
        Add("ENG", "Literature & Criticism", "Written comparative literary analyses applying two critical theory lenses", true, 3);
        Add("ENG", "Speaking & Translation", "Built a debate/recorded-speech portfolio and peer-reviewed presentations", false, 4);
        Add("ENG", "Speaking & Translation", "Completed a Bangla-English translation portfolio with commentary", false, 5);
        Add("ENG", "Teaching, Research & Editing", "Designed a mini English lesson plan, rubric, and vocabulary resource", false, 6);
        Add("ENG", "Teaching, Research & Editing", "Conducted a research study on writing, media language, or bilingualism", false, 7);
        Add("ENG", "Teaching, Research & Editing", "Published editorial/copyediting samples in a blog, newsletter, or literary zine", false, 8);

        // 7. ARCH
        Add("ARCH", "Design & Graphics", "Completed concept-to-presentation studio projects (residence/community space)", true, 1);
        Add("ARCH", "Design & Graphics", "Produced a full drawing set (plans, sections, elevations) in AutoCAD/hand drawing", true, 2);
        Add("ARCH", "Materials & Structures", "Prepared material comparison boards and wall-section detailing", false, 3);
        Add("ARCH", "Materials & Structures", "Created structural grid concepts (reviewed with qualified instructors)", false, 4);
        Add("ARCH", "Climate & Urban Design", "Performed sun-path, shading, and daylight analysis using Climate Consultant/Ladybug", false, 5);
        Add("ARCH", "Climate & Urban Design", "Completed a neighborhood mapping or public-space redesign using QGIS", false, 6);
        Add("ARCH", "BIM & Portfolio", "Built a coordinated BIM model and rendered walkthrough (Revit/SketchUp/Blender)", false, 7);
        Add("ARCH", "BIM & Portfolio", "Curated sketches, drawings, models, and renders into an edited design portfolio", false, 8);

        // 8. LLB
        Add("LLB", "Legal Research & Core Law", "Drafted verified case briefs, statute analyses, and legal research memos", true, 1);
        Add("LLB", "Legal Research & Core Law", "Built a constitutional & administrative law case-note portfolio", false, 2);
        Add("LLB", "Contracts, Property & Corporate", "Analyzed contract clauses and prepared a plain-language contract checklist", true, 3);
        Add("LLB", "Contracts, Property & Corporate", "Completed a hypothetical property transaction & company-law compliance checklist", false, 4);
        Add("LLB", "Procedure & Advocacy", "Prepared a criminal procedure flowchart and evidence issue-spotting case file", false, 5);
        Add("LLB", "Procedure & Advocacy", "Participated in moot court, mock trial, or client-interviewing simulation", false, 6);
        Add("LLB", "Human Rights & Drafting", "Drafted a moot memorial, legal opinion, or public legal-awareness brief", false, 7);
        Add("LLB", "Ethics & Portfolio", "Verified all work against current official laws under qualified supervision", true, 8);

        // 9. PHARM
        Add("PHARM", "Pharmaceutics & Chemistry", "Completed literature-based dosage-form and drug-structure (PubChem) comparisons", true, 1);
        Add("PHARM", "Pharmaceutics & Chemistry", "Prepared an evidence-based pharmacology drug-class & mechanism infographic", false, 2);
        Add("PHARM", "Analysis & PK", "Simulated educational PK curves and calibration-curve/HPLC method comparisons", false, 3);
        Add("PHARM", "Analysis & PK", "Followed approved biosafety protocols for all supervised microbiology lab work", true, 4);
        Add("PHARM", "Clinical & QA/GMP", "Completed a simulated medication-review case and patient-safety leaflet", false, 5);
        Add("PHARM", "Clinical & QA/GMP", "Drafted a mock SOP, deviation report, or stability-data dashboard (GMP/GLP)", false, 6);
        Add("PHARM", "Research & Regulations", "Conducted a literature review or anonymized-dataset analysis using PubMed/SPSS/R", false, 7);
        Add("PHARM", "Research & Regulations", "Adhered strictly to national Pharmacy Council & institutional lab regulations", true, 8);

        return items;
    }
}
