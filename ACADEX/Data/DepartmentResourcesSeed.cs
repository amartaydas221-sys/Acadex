using AcadexMvc.Models;

namespace AcadexMvc.Data;

/// <summary>
/// Curated learning resources across all 9 departments and shared research/collaboration tools.
/// </summary>
public static class DepartmentResourcesSeed
{
    public static List<LearningResource> GetAllDefaultResources()
    {
        var items = new List<LearningResource>();
        int id = 1;

        void Add(string category, string platform, string url)
        {
            items.Add(new LearningResource
            {
                Id = id,
                DisplayOrder = id,
                Category = category,
                PlatformName = platform,
                Url = url
            });
            id++;
        }

        // CSE (16)
        Add("CSE · C++", "LearnCpp", "https://www.learncpp.com/");
        Add("CSE · DSA", "NeetCode", "https://neetcode.io/");
        Add("CSE · Visual DSA", "VisuAlgo", "https://visualgo.net/");
        Add("CSE · Competitive Programming", "Codeforces", "https://codeforces.com/");
        Add("CSE · Coding Interviews", "LeetCode", "https://leetcode.com/");
        Add("CSE · Problem Set", "CSES Problem Set", "https://cses.fi/problemset/");
        Add("CSE · Web Docs", "MDN Web Docs", "https://developer.mozilla.org/");
        Add("CSE · Frontend Practice", "Frontend Mentor", "https://www.frontendmentor.io/");
        Add("CSE · Full-Stack", "freeCodeCamp", "https://www.freecodecamp.org/");
        Add("CSE · C# & .NET", "Microsoft .NET Docs", "https://learn.microsoft.com/en-us/dotnet/");
        Add("CSE · SQL Practice", "SQLBolt", "https://sqlbolt.com/");
        Add("CSE · AI & Data Science", "Kaggle Learn", "https://www.kaggle.com/learn");
        Add("CSE · NLP & Transformers", "Hugging Face Learn", "https://huggingface.co/learn");
        Add("CSE · Computer Vision", "OpenCV Docs", "https://docs.opencv.org/");
        Add("CSE · Cybersecurity", "TryHackMe", "https://tryhackme.com/");
        Add("CSE · Software Testing", "Playwright Docs", "https://playwright.dev/");

        // EEE (8)
        Add("EEE · Circuit Simulator", "Falstad Circuit Simulator", "https://www.falstad.com/circuit/");
        Add("EEE · SPICE & Analog", "Analog Devices LTspice", "https://www.analog.com/en/resources/design-tools-and-calculators/ltspice-simulator.html");
        Add("EEE · PCB Design", "KiCad EDA", "https://www.kicad.org/");
        Add("EEE · Digital Logic", "Logisim Evolution", "https://github.com/logisim-evolution/logisim-evolution");
        Add("EEE · Control & Simulink", "MATLAB & Simulink Onramp", "https://matlabacademy.mathworks.com/");
        Add("EEE · Embedded & IoT", "Arduino Docs", "https://docs.arduino.cc/");
        Add("EEE · ESP32 Firmware", "Espressif ESP-IDF Docs", "https://docs.espressif.com/");
        Add("EEE · Electronics Theory", "All About Circuits", "https://www.allaboutcircuits.com/");

        // IPE (7)
        Add("IPE · 3D CAD", "FreeCAD Documentation", "https://wiki.freecad.org/");
        Add("IPE · CAD & CAM", "Autodesk Fusion Learn", "https://www.autodesk.com/learn");
        Add("IPE · BI Dashboards", "Microsoft Learn Power BI", "https://learn.microsoft.com/en-us/power-bi/");
        Add("IPE · Optimization", "Google OR-Tools", "https://developers.google.com/optimization");
        Add("IPE · Discrete Simulation", "SimPy Documentation", "https://simpy.readthedocs.io/");
        Add("IPE · Six Sigma & Quality", "ASQ Quality Resources", "https://asq.org/quality-resources");
        Add("IPE · Operations & SCM", "MIT OpenCourseWare", "https://ocw.mit.edu/");

        // BBA (7)
        Add("BBA · Finance & Modeling", "Corporate Finance Institute", "https://corporatefinanceinstitute.com/resources/");
        Add("BBA · Accounting", "AccountingCoach", "https://www.accountingcoach.com/");
        Add("BBA · Economic Data", "World Bank Open Data", "https://data.worldbank.org/");
        Add("BBA · Market Research", "Google Trends", "https://trends.google.com/");
        Add("BBA · Digital Marketing", "Google Skillshop", "https://skillshop.withgoogle.com/");
        Add("BBA · Business Strategy", "Strategyzer Canvas Library", "https://www.strategyzer.com/library");
        Add("BBA · Analytics & BI", "Microsoft Power BI Training", "https://learn.microsoft.com/en-us/training/powerplatform/power-bi");

        // MMC (7)
        Add("MMC · Video Editing", "DaVinci Resolve Training", "https://www.blackmagicdesign.com/products/davinciresolve/training");
        Add("MMC · Audio & Podcasting", "Audacity Guides", "https://support.audacityteam.org/");
        Add("MMC · Data Journalism", "Datawrapper Academy", "https://academy.datawrapper.de/");
        Add("MMC · Visual Storytelling", "Flourish Studio", "https://flourish.studio/");
        Add("MMC · Reporting & Ethics", "Poynter Journalism", "https://www.poynter.org/");
        Add("MMC · Photo Editing", "Darktable User Manual", "https://docs.darktable.org/");
        Add("MMC · Digital Publishing", "WordPress Learn", "https://learn.wordpress.org/");

        // English (7)
        Add("English · Academic Writing", "Purdue OWL", "https://owl.purdue.edu/");
        Add("English · Corpus Linguistics", "AntConc Corpus Toolkit", "https://www.laurenceanthony.net/software/antconc/");
        Add("English · Phonetics", "Praat Official", "https://www.fon.hum.uva.nl/praat/");
        Add("English · Classic Literature", "Project Gutenberg", "https://www.gutenberg.org/");
        Add("English · Language Teaching", "TeachingEnglish", "https://www.teachingenglish.org.uk/");
        Add("English · Usage & Grammar", "Cambridge Dictionary", "https://dictionary.cambridge.org/");
        Add("English · Open Literature", "Standard Ebooks", "https://standardebooks.org/");

        // Architecture (7)
        Add("Architecture · GIS & Urban", "QGIS Documentation", "https://docs.qgis.org/");
        Add("Architecture · Climate & Solar", "Ladybug Tools", "https://www.ladybug.tools/");
        Add("Architecture · 3D & Rendering", "Blender Documentation", "https://docs.blender.org/");
        Add("Architecture · Vector & Boards", "Inkscape Learn", "https://inkscape.org/learn/");
        Add("Architecture · Case Studies", "ArchDaily", "https://www.archdaily.com/");
        Add("Architecture · CAD & BIM", "Autodesk Learning", "https://www.autodesk.com/learn");
        Add("Architecture · Sustainable Design", "2030 Palette", "https://www.2030palette.org/");

        // LLB (7)
        Add("LLB · National Statutes", "Official Laws Portal", "http://bdlaws.minlaw.gov.bd/");
        Add("LLB · Supreme Court", "Supreme Court Portal", "https://www.supremecourt.gov.bd/");
        Add("LLB · Case Law Search", "Google Scholar Case Law", "https://scholar.google.com/");
        Add("LLB · Legal Reference", "Cornell LII", "https://www.law.cornell.edu/");
        Add("LLB · International Law", "UN Treaty Collection", "https://treaties.un.org/");
        Add("LLB · Human Rights", "OHCHR Resources", "https://www.ohchr.org/");
        Add("LLB · Legal Journals", "DOAJ Open Law Journals", "https://doaj.org/");

        // Pharmacy (7)
        Add("Pharmacy · Biomedical Papers", "PubMed (NCBI)", "https://pubmed.ncbi.nlm.nih.gov/");
        Add("Pharmacy · Drug Chemistry", "PubChem (NCBI)", "https://pubchem.ncbi.nlm.nih.gov/");
        Add("Pharmacy · Clinical Trials", "ClinicalTrials.gov", "https://clinicaltrials.gov/");
        Add("Pharmacy · Quality & GMP", "WHO GMP Standards", "https://www.who.int/teams/health-product-policy-and-standards/standards-and-specifications/norms-and-standards/gmp");
        Add("Pharmacy · ICH Guidelines", "ICH Guidelines", "https://www.ich.org/page/ich-guidelines");
        Add("Pharmacy · Drug Reference", "DrugBank Online", "https://go.drugbank.com/");
        Add("Pharmacy · Biostatistics", "R for Data Science", "https://r4ds.hadley.nz/");

        // Shared (5)
        Add("Shared · Academic Search", "Google Scholar", "https://scholar.google.com/");
        Add("Shared · Literature Discovery", "Semantic Scholar", "https://www.semanticscholar.org/");
        Add("Shared · Citations", "Zotero", "https://www.zotero.org/");
        Add("Shared · Academic Writing", "Overleaf Learn", "https://www.overleaf.com/learn");
        Add("Shared · Version Control", "GitHub Skills", "https://skills.github.com/");

        return items;
    }
}
