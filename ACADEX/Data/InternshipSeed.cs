using AcadexMvc.Models;

namespace AcadexMvc.Data;

/// <summary>
/// Provides default multi-company, multi-department internship vacancies when SQL Server tables are not yet populated.
/// </summary>
public static class InternshipSeed
{
    public static List<Company> GetDefaultCompanies() =>
    [
        new() { Id = 1, Name = "NovaTech Systems", IndustrySector = "Software & Cloud", Location = "Dhaka", ContactEmail = "careers@novatech.example.com", WebsiteUrl = "https://novatech.example.com", IsVerifiedAuthority = true },
        new() { Id = 2, Name = "VoltGrid Energy & Automation", IndustrySector = "Power & Embedded Engineering", Location = "Gazipur / Dhaka", ContactEmail = "hr@voltgrid.example.com", WebsiteUrl = "https://voltgrid.example.com", IsVerifiedAuthority = true },
        new() { Id = 3, Name = "Apex Precision Manufacturing", IndustrySector = "Industrial & Supply Chain", Location = "Chattogram", ContactEmail = "talent@apexmfg.example.com", WebsiteUrl = "https://apexmfg.example.com", IsVerifiedAuthority = true },
        new() { Id = 4, Name = "Crescent Capital & Insights", IndustrySector = "Finance, Media & Legal Advisory", Location = "Dhaka", ContactEmail = "internships@crescent.example.com", WebsiteUrl = "https://crescent.example.com", IsVerifiedAuthority = true },
        new() { Id = 5, Name = "Healix Pharmaceuticals Ltd.", IndustrySector = "Pharmaceuticals & Clinical QA", Location = "Tongi / Dhaka", ContactEmail = "qa-careers@healix.example.com", WebsiteUrl = "https://healix.example.com", IsVerifiedAuthority = true }
    ];

    public static List<InternshipVacancy> GetDefaultVacancies()
    {
        var companies = GetDefaultCompanies();
        return
        [
            new()
            {
                Id = 1, CompanyId = 1, Company = companies[0],
                Title = "Junior ASP.NET Core & React Intern",
                DepartmentCode = "CSE", RoleType = "Internship", WorkMode = "Hybrid",
                Location = "Dhaka", StipendOrSalary = "$250 / month",
                RequiredSkills = "C#, ASP.NET Core MVC, SQL Server, React, Git",
                Description = "Join NovaTech's product engineering team to build REST APIs, Razor views, and SQL Server modules alongside senior mentors.",
                Deadline = DateTime.UtcNow.AddDays(25)
            },
            new()
            {
                Id = 2, CompanyId = 1, Company = companies[0],
                Title = "Applied AI & Data Science Graduate Trainee",
                DepartmentCode = "CSE", RoleType = "Graduate Role", WorkMode = "On-site",
                Location = "Dhaka", StipendOrSalary = "$350 / month",
                RequiredSkills = "Python, Pandas, Scikit-learn, NLP, SQL",
                Description = "Work on document classification, data pipelines, and model evaluation dashboards.",
                Deadline = DateTime.UtcNow.AddDays(30)
            },
            new()
            {
                Id = 3, CompanyId = 2, Company = companies[1],
                Title = "Embedded Firmware & IoT Engineering Intern",
                DepartmentCode = "EEE", RoleType = "Internship", WorkMode = "On-site",
                Location = "Dhaka", StipendOrSalary = "$220 / month",
                RequiredSkills = "Embedded C/C++, ESP32, KiCad, LTspice, Sensor Interfacing",
                Description = "Design smart-grid monitoring PCBs, simulate analog front-ends, and test ESP32 telemetry under senior engineer supervision.",
                Deadline = DateTime.UtcNow.AddDays(20)
            },
            new()
            {
                Id = 4, CompanyId = 3, Company = companies[2],
                Title = "Operations, Six Sigma & Supply Chain Intern",
                DepartmentCode = "IPE", RoleType = "Internship", WorkMode = "On-site",
                Location = "Chattogram", StipendOrSalary = "$230 / month",
                RequiredSkills = "AutoCAD, Excel Solver, Power BI, DMAIC, Line Balancing",
                Description = "Assist production planners with assembly-line balancing, defect Pareto dashboards, and inventory optimization.",
                Deadline = DateTime.UtcNow.AddDays(28)
            },
            new()
            {
                Id = 5, CompanyId = 4, Company = companies[3],
                Title = "Financial Modeling & Business Analytics Intern",
                DepartmentCode = "BBA", RoleType = "Internship", WorkMode = "Hybrid",
                Location = "Dhaka", StipendOrSalary = "$210 / month",
                RequiredSkills = "Excel Modeling, NPV/IRR, Power BI, Market Research",
                Description = "Support corporate valuation workbooks, industry trend briefs, and executive KPI reporting.",
                Deadline = DateTime.UtcNow.AddDays(22)
            },
            new()
            {
                Id = 6, CompanyId = 4, Company = companies[3],
                Title = "Digital Content, PR & Editorial Intern",
                DepartmentCode = "MMC", RoleType = "Internship", WorkMode = "Remote",
                Location = "Remote", StipendOrSalary = "$180 / month",
                RequiredSkills = "News & Feature Writing, DaVinci Resolve, Canva, Datawrapper",
                Description = "Produce multimedia newsletters, short-form campaign videos, and data-driven stories.",
                Deadline = DateTime.UtcNow.AddDays(18)
            },
            new()
            {
                Id = 7, CompanyId = 4, Company = companies[3],
                Title = "Technical Writing & Editorial Associate",
                DepartmentCode = "ENG", RoleType = "Graduate Role", WorkMode = "Hybrid",
                Location = "Dhaka", StipendOrSalary = "$240 / month",
                RequiredSkills = "Copyediting, Academic/Technical Writing, Translation, Zotero",
                Description = "Edit research reports, client proposals, and bilingual English-Bangla publications.",
                Deadline = DateTime.UtcNow.AddDays(26)
            },
            new()
            {
                Id = 8, CompanyId = 3, Company = companies[2],
                Title = "BIM & Sustainable Architecture Trainee",
                DepartmentCode = "ARCH", RoleType = "Internship", WorkMode = "On-site",
                Location = "Dhaka", StipendOrSalary = "$220 / month",
                RequiredSkills = "Revit, AutoCAD, SketchUp, Climate Analysis, Detailing",
                Description = "Assist senior architects with BIM coordination models, daylight studies, and presentation drawing sets.",
                Deadline = DateTime.UtcNow.AddDays(32)
            },
            new()
            {
                Id = 9, CompanyId = 4, Company = companies[3],
                Title = "Corporate Compliance & Legal Research Intern",
                DepartmentCode = "LLB", RoleType = "Internship", WorkMode = "On-site",
                Location = "Dhaka", StipendOrSalary = "$200 / month",
                RequiredSkills = "Statutory Research, Contract Review, Case Briefing, Legal Drafting",
                Description = "Support corporate legal counsel with compliance checklists, contract clause reviews, and case memos under supervision.",
                Deadline = DateTime.UtcNow.AddDays(24)
            },
            new()
            {
                Id = 10, CompanyId = 5, Company = companies[4],
                Title = "Pharmaceutical QA & Regulatory Affairs Intern",
                DepartmentCode = "PHARM", RoleType = "Internship", WorkMode = "On-site",
                Location = "Tongi / Dhaka", StipendOrSalary = "$230 / month",
                RequiredSkills = "GMP/GLP Documentation, HPLC Concepts, SOP Writing, Biostatistics",
                Description = "Train alongside QA specialists on stability-data dashboards, deviation documentation, and regulatory dossiers.",
                Deadline = DateTime.UtcNow.AddDays(27)
            }
        ];
    }
}
