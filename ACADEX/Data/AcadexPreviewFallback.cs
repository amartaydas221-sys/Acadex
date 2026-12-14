using AcadexMvc.Models;
using AcadexMvc.Models.ViewModels;

namespace AcadexMvc.Data;

/// <summary>
/// Provides default preview records when ACADEXDb has not yet been executed in SSMS.
/// </summary>
public static class AcadexPreviewFallback
{
    public static List<CareerPath> GetDefaultCareerPaths() =>
    [
        new CareerPath
        {
            Id = 1,
            Title = "Software Engineering / Full-Stack",
            Slug = "software-engineering-fullstack",
            Category = "Software Engineering",
            Description = "Build scalable end-to-end web applications combining modern frontends, REST APIs, databases, and automated testing.",
            MatchBaselinePercent = 92,
            RelevantCourses = "C++, Data Structures, Algorithms, C#, Database, Web Technology, Advanced Web Technology, ASP.NET Core MVC, SQT",
            AdditionalLearning = "React or modern frontend framework, REST APIs, Git & GitHub, Docker, SQL optimization, cloud deployment, software architecture & testing",
            PortfolioTarget = "3-4 complete full-stack applications"
        },
        new CareerPath
        {
            Id = 2,
            Title = "AI / Machine Learning Engineering",
            Slug = "ai-ml-engineering",
            Category = "AI & Machine Learning",
            Description = "Train, evaluate, and deploy machine learning, NLP, and computer vision models on real-world datasets.",
            MatchBaselinePercent = 89,
            RelevantCourses = "Programming, Algorithms, Artificial Intelligence, Machine Learning, NLP, Data Science, CVPR, Data Mining",
            AdditionalLearning = "Python, PyTorch, TensorFlow, Hugging Face, model deployment, MLOps fundamentals",
            PortfolioTarget = "3-4 complete AI/ML projects"
        },
        new CareerPath
        {
            Id = 3,
            Title = "Data Science / Data Analyst",
            Slug = "data-science-analyst",
            Category = "Data & Analytics",
            Description = "Convert raw datasets into actionable insights, statistical analyses, and interactive executive dashboards.",
            MatchBaselinePercent = 86,
            RelevantCourses = "Database Management System, Statistics, Machine Learning, Data Science, Data Mining",
            AdditionalLearning = "Advanced SQL, Excel, Power BI, Tableau, Python analytics, statistical interpretation",
            PortfolioTarget = "3 data-analysis projects and 2 interactive dashboards"
        },
        new CareerPath
        {
            Id = 4,
            Title = "Cybersecurity",
            Slug = "cybersecurity",
            Category = "Security & Systems",
            Description = "Protect networks, systems, and web applications through defensive architecture, analysis, and authorized labs.",
            MatchBaselinePercent = 84,
            RelevantCourses = "Programming, Algorithms, Computer Networks, Network Security, Database, Operating Systems",
            AdditionalLearning = "Linux, networking fundamentals, ethical hacking basics, authorized security labs, incident analysis, defensive security",
            PortfolioTarget = "Security lab reports and defensive security projects"
        },
        new CareerPath
        {
            Id = 5,
            Title = "Research / Higher Studies",
            Slug = "research-higher-studies",
            Category = "Academic Research",
            Description = "Conduct systematic literature reviews, reproducible experiments, statistical analysis, and publishable papers.",
            MatchBaselinePercent = 82,
            RelevantCourses = "Research Methodology, Statistics, Domain Electives across CSE, EEE, English, Law, or Pharmacy",
            AdditionalLearning = "Literature review, experimental design, academic writing, reproducible research, statistical analysis",
            PortfolioTarget = "A research paper, reproducible experiments, and a well-documented research repository"
        },
        new CareerPath
        {
            Id = 6,
            Title = "Embedded Systems, Power & Control (EEE)",
            Slug = "eee-embedded-power",
            Category = "EEE & Hardware",
            Description = "Design electrical circuits, PCBs, embedded firmware, power systems, and renewable energy prototypes.",
            MatchBaselinePercent = 90,
            RelevantCourses = "Circuit Analysis, Electronics, Digital Logic, Electrical Machines, Power Systems, Control Systems, Microcontrollers",
            AdditionalLearning = "LTspice, KiCad, MATLAB/Simulink, Arduino/ESP32, ETAP, PVsyst, lab safety protocols",
            PortfolioTarget = "Circuit simulations, PCB layouts, microcontroller code, and measured lab demonstrations"
        },
        new CareerPath
        {
            Id = 7,
            Title = "Operations, Supply Chain & Quality (IPE)",
            Slug = "ipe-operations-quality",
            Category = "Industrial & Production",
            Description = "Optimize manufacturing systems, logistics, Six Sigma quality, and Industry 4.0 analytics.",
            MatchBaselinePercent = 88,
            RelevantCourses = "Engineering Drawing/CAD, Manufacturing Processes, Operations Research, Production Planning, Quality & Six Sigma, Supply Chain",
            AdditionalLearning = "AutoCAD, SolidWorks, Excel Solver, Python PuLP, Minitab, Power BI, SimPy",
            PortfolioTarget = "Process-improvement case study, optimization model, CAD assembly, and KPI dashboard"
        },
        new CareerPath
        {
            Id = 8,
            Title = "Finance, Marketing & Business Analytics (BBA)",
            Slug = "bba-finance-marketing-analytics",
            Category = "Business & Management",
            Description = "Build financial models, consumer marketing strategies, KPI dashboards, and validated venture plans.",
            MatchBaselinePercent = 87,
            RelevantCourses = "Financial & Cost Accounting, Corporate Finance, Marketing Management, Business Statistics, Economics, Strategy",
            AdditionalLearning = "Excel financial modeling, Power BI, SPSS, Google Trends, Canva, Business Model Canvas",
            PortfolioTarget = "Financial model, Power BI dashboard, market research report, and business pitch deck"
        },
        new CareerPath
        {
            Id = 9,
            Title = "Journalism, Media, PR & Communications (MMC / English)",
            Slug = "media-communications-english",
            Category = "Media & Humanities",
            Description = "Produce multimedia journalism, video/audio stories, PR campaigns, translations, and editorial publications.",
            MatchBaselinePercent = 86,
            RelevantCourses = "News Writing, Media Ethics, Video & Audio Production, PR, Academic Writing, Linguistics, Translation, Editing",
            AdditionalLearning = "DaVinci Resolve, Audacity, Lightroom, WordPress, Datawrapper, Zotero, AntConc",
            PortfolioTarget = "Published articles, video/podcast showreel, PR campaign plan, and writing/translation samples"
        },
        new CareerPath
        {
            Id = 10,
            Title = "Architecture, BIM & Urban Design (ARCH)",
            Slug = "architecture-bim-urban",
            Category = "Design & Built Environment",
            Description = "Deliver climate-responsive architectural concepts, coordinated BIM models, and urban public-space studies.",
            MatchBaselinePercent = 89,
            RelevantCourses = "Design Studio, Architectural Graphics, Materials & Construction, Structures, Environmental Design, Urban Design, BIM",
            AdditionalLearning = "AutoCAD, Revit, SketchUp, Rhino, Blender, Enscape, Climate Consultant, QGIS",
            PortfolioTarget = "Process sketches, coordinated drawing sets, 3D BIM models, renderings, and curated design boards"
        },
        new CareerPath
        {
            Id = 11,
            Title = "Legal Practice, Compliance & Advocacy (LLB)",
            Slug = "llb-legal-advocacy",
            Category = "Law & Policy",
            Description = "Develop legal research, contract drafting, statutory interpretation, moot court advocacy, and compliance skills.",
            MatchBaselinePercent = 85,
            RelevantCourses = "Legal Method, Constitutional Law, Contract Law, Criminal Law, Evidence, Property Law, Corporate Law, Moot Court",
            AdditionalLearning = "Official statute portals, case briefing, legal drafting, moot memorials, client interviewing",
            PortfolioTarget = "Verified legal research memos, case briefs, moot court memorials, and drafting samples"
        },
        new CareerPath
        {
            Id = 12,
            Title = "Pharmaceutical QA, Clinical & Research (Pharmacy)",
            Slug = "pharmacy-qa-clinical-research",
            Category = "Pharmacy & Healthcare",
            Description = "Build competencies in formulation analysis, GMP/QA documentation, pharmacovigilance, and biostatistics.",
            MatchBaselinePercent = 88,
            RelevantCourses = "Pharmaceutics, Medicinal Chemistry, Pharmacology, Pharmacokinetics, Analysis, Clinical Pharmacy, QA & Regulatory Affairs",
            AdditionalLearning = "PubMed, PubChem, GMP/ICH guidelines, Excel/SPSS/R biostatistics, supervised lab instrumentation",
            PortfolioTarget = "Literature reviews, SOP & deviation exercises, PK/stability data analysis, and research posters"
        }
    ];

    public static Student GetDefaultStudent()
    {
        var paths = GetDefaultCareerPaths();
        return new Student
        {
            Id = 1,
            FullName = "Amartay Das",
            FirstName = "Amartay",
            Email = "amartay@acadex.edu",
            Initials = "AD",
            AvatarBgHex = "#FDE4CF",
            AvatarTextHex = "#B45309",
            CareerPathId = 1,
            CareerPath = paths[0],
            CareerMatchPercent = 92,
            WeeklyProgressPercent = 68,
            LearningStreakDays = 12,
            SkillScore = 74,
            SkillScoreDeltaPercent = 12
        };
    }

    public static LandingPageViewModel GetDefaultLandingViewModel()
    {
        var amartay = GetDefaultStudent();
        return new LandingPageViewModel
        {
            FeaturedStudent = amartay,
            CareerMatchTitle = "Full-Stack Engineer",
            TotalStudentsCount = 2000,
            UsingDatabase = false,
            SocialProofStudents =
            [
                amartay,
                new Student { Id = 2, FullName = "Emon", FirstName = "Emon", Email = "emon@acadex.edu", Initials = "EM", AvatarBgHex = "#DBEAFE", AvatarTextHex = "#1D4ED8" },
                new Student { Id = 3, FullName = "Sajid", FirstName = "Sajid", Email = "sajid@acadex.edu", Initials = "SJ", AvatarBgHex = "#EDE9FE", AvatarTextHex = "#6D28D9" }
            ],
            Milestones =
            [
                new RoadmapMilestone { Id = 1, StudentId = 1, StepOrder = 1, Title = "JavaScript Foundations", Description = "Core ES6+, async/await, DOM APIs, and problem-solving patterns.", ProgressPercent = 100, IsCompleted = true, EstimatedHours = 24 },
                new RoadmapMilestone { Id = 2, StudentId = 1, StepOrder = 2, Title = "React Development", Description = "Component architecture, hooks, state management, and routing.", ProgressPercent = 60, IsCompleted = false, EstimatedHours = 32 },
                new RoadmapMilestone { Id = 3, StudentId = 1, StepOrder = 3, Title = "Backend & APIs", Description = "RESTful endpoints, SQL Server persistence, and auth flows.", ProgressPercent = 0, IsCompleted = false, EstimatedHours = 28 }
            ],
            Skills =
            [
                new SkillBreakdown { Id = 1, StudentId = 1, SkillName = "Programming & DSA", ProficiencyPercent = 82, BarColorHex = "#10B981", DisplayOrder = 1 },
                new SkillBreakdown { Id = 2, StudentId = 1, SkillName = "Web & ASP.NET Core", ProficiencyPercent = 64, BarColorHex = "#8B5CF6", DisplayOrder = 2 },
                new SkillBreakdown { Id = 3, StudentId = 1, SkillName = "SQL & System Design", ProficiencyPercent = 76, BarColorHex = "#F59E0B", DisplayOrder = 3 }
            ]
        };
    }

    public static List<CseCourse> GetDefaultCourses() =>
    [
        new() { Id = 1, CourseNumber = 1, Title = "C++ Programming", PartName = "Part 1: Programming & Software Development", MainObjective = "Become comfortable writing programs independently and solving logical problems.", AcademyTopics = "Variables, data types, loops, functions|Arrays and strings|Pointers and references|Classes and objects|Inheritance and polymorphism|File handling|Standard Template Library (STL)", OutsideAcademySkills = "Problem-solving fundamentals|Memory management|OOP practice|Debugging and code tracing|STL: vector, string, map, unordered_map, set, stack, queue, priority_queue|Sorting and searching functions|Basic time and space complexity", ToolsAndPlatforms = "HackerRank (https://www.hackerrank.com/)|Codeforces (https://codeforces.com/)|CSES Problem Set (https://cses.fi/problemset/)|LearnCpp (https://www.learncpp.com/)|Exercism (https://exercism.org/)", PracticalProjects = "Student Management System|Banking Management System|Library Management System", ExpectedOutcome = "You can independently write, debug, and explain C++ programs.", RecommendedSemester = 1, CareerPathId = 1 },
        new() { Id = 2, CourseNumber = 2, Title = "Data Structures", PartName = "Part 1: Programming & Software Development", MainObjective = "Understand how data is stored, accessed, and managed efficiently.", AcademyTopics = "Arrays|Linked Lists|Stacks|Queues|Trees and Binary Search Trees|Heaps|Hash Tables|Graphs", OutsideAcademySkills = "Two-pointer technique|Sliding window|Linked-list reversal and cycle detection|Monotonic stack|Circular queue and deque|Tree traversal: preorder, inorder, postorder, level order|Heap and priority queue applications|Hashing and collision concepts|Graph representation, BFS, and DFS|Time and space complexity analysis", ToolsAndPlatforms = "LeetCode (https://leetcode.com/)|GeeksforGeeks (https://www.geeksforgeeks.org/)|VisuAlgo (https://visualgo.net/)|NeetCode (https://neetcode.io/)", PracticalProjects = "Implement major data structures from scratch|Solve 10-20 problems per major data structure|Visualize how each structure works|Compare time and space complexity of alternatives", ExpectedOutcome = "You can select an appropriate data structure for a programming problem.", RecommendedSemester = 3, CareerPathId = 1 },
        new() { Id = 3, CourseNumber = 3, Title = "Algorithms", PartName = "Part 1: Programming & Software Development", MainObjective = "Learn to solve problems correctly and efficiently.", AcademyTopics = "Searching|Sorting|Recursion|Greedy algorithms|Divide and conquer|Dynamic programming|Graph algorithms", OutsideAcademySkills = "Binary-search patterns|Backtracking|Interval and scheduling problems|Divide-and-conquer problem solving|1D and 2D dynamic programming|BFS and DFS applications|Dijkstra shortest-path algorithm|Minimum spanning tree|Complexity analysis and optimization", ToolsAndPlatforms = "Codeforces (https://codeforces.com/)|LeetCode (https://leetcode.com/)|AtCoder (https://atcoder.jp/)|CSES Problem Set (https://cses.fi/problemset/)", PracticalProjects = "Build towards 150-200 understood problems|Participate in 2+ contests per month|Keep a notebook of mistakes and patterns|Revisit unsolved problems independently", ExpectedOutcome = "You can solve unfamiliar programming problems and explain why your solution works.", RecommendedSemester = 4, CareerPathId = 1 },
        new() { Id = 4, CourseNumber = 4, Title = "Web Technology", PartName = "Part 1: Programming & Software Development", MainObjective = "Become capable of building responsive and accessible frontend websites.", AcademyTopics = "HTML|CSS|JavaScript|Forms|Bootstrap", OutsideAcademySkills = "Semantic HTML and accessibility|CSS Flexbox and Grid|Responsive design|JavaScript DOM manipulation|Modern JavaScript (ES6+)|Promises and async/await|Form validation|Browser Developer Tools|Git and GitHub|React fundamentals|TypeScript basics|Figma basics", ToolsAndPlatforms = "freeCodeCamp (https://www.freecodecamp.org/)|Frontend Mentor (https://www.frontendmentor.io/)|MDN Web Docs (https://developer.mozilla.org/)", PracticalProjects = "Personal portfolio website|University student portal frontend|E-commerce frontend|Weather dashboard using an API", ExpectedOutcome = "You can build responsive frontend applications rather than only static HTML pages.", RecommendedSemester = 6, CareerPathId = 1 },
        new() { Id = 5, CourseNumber = 5, Title = "C# Programming", PartName = "Part 1: Programming & Software Development", MainObjective = "Become proficient in modern C# and object-oriented application development.", AcademyTopics = "C# syntax|OOP|Collections|Exception handling|LINQ|File handling|Delegates and events|Asynchronous programming", OutsideAcademySkills = "Modern C# features|SOLID principles|List, Dictionary, and HashSet|Logging and debugging|LINQ for practical data queries|JSON serialization|Tasks and async/await|.NET CLI|NuGet packages|Dependency Injection|Entity Framework Core|Unit testing with xUnit or NUnit", ToolsAndPlatforms = "Microsoft .NET Documentation (https://learn.microsoft.com/en-us/dotnet/)", PracticalProjects = "Inventory Management System|Banking Application|Employee Management System", ExpectedOutcome = "You can write maintainable C# applications and understand the .NET ecosystem.", RecommendedSemester = 2, CareerPathId = 1 },
        new() { Id = 6, CourseNumber = 6, Title = "Database Management System", PartName = "Part 1: Programming & Software Development", MainObjective = "Design, query, and manage real-world relational databases.", AcademyTopics = "ER diagrams|Normalization|SQL queries|Joins|Primary and foreign keys|Transactions|Views|Stored procedures and triggers", OutsideAcademySkills = "Real-world database design|Complex joins and subqueries|Indexes and query optimization|Referential integrity|ACID properties|Database backup and recovery|Transactions and concurrency basics|Practical database security", ToolsAndPlatforms = "SQL Server Management Studio|MySQL Workbench|phpMyAdmin|PostgreSQL|MongoDB|SQLBolt (https://sqlbolt.com/)|HackerRank SQL (https://www.hackerrank.com/domains/sql)|LeetCode Database (https://leetcode.com/problemset/database/)", PracticalProjects = "Hospital Management Database|University Management Database|E-commerce Database", ExpectedOutcome = "You can design a normalized database and write complex queries for applications.", RecommendedSemester = 3, CareerPathId = 3 },
        new() { Id = 7, CourseNumber = 7, Title = "Advanced Web Technology", PartName = "Part 1: Programming & Software Development", MainObjective = "Move from static websites to full-stack applications.", AcademyTopics = "Full-stack architecture|Backend integration|Session & token flows", OutsideAcademySkills = "React or modern frontend framework|REST API integration|HTTP methods and status codes|JSON data handling|Authentication and authorization|JWT and session management|State management|API testing with Postman|Deployment and hosting|Git branching and team collaboration|Basic security practices", ToolsAndPlatforms = "Postman|Git & GitHub|Modern Frontend Frameworks", PracticalProjects = "Job Portal|Online Learning Platform|E-commerce Application|Appointment Booking System", ExpectedOutcome = "You can connect frontend applications to backend services and work with APIs.", RecommendedSemester = 6, CareerPathId = 1 },
        new() { Id = 8, CourseNumber = 8, Title = "ASP.NET Core MVC", PartName = "Part 1: Programming & Software Development", MainObjective = "Become capable of building complete database-driven .NET web applications.", AcademyTopics = "MVC architecture|Controllers|Models|Views|Razor and Tag Helpers|Entity Framework Core|CRUD operations|Authentication|Validation", OutsideAcademySkills = "REST API development|DTOs and ViewModels|Clean Architecture fundamentals|Advanced Entity Framework Core|ASP.NET Core Identity|Role-based authorization|Pagination, sorting, and filtering|Dependency Injection|Logging and exception handling|Swagger/OpenAPI|Unit and integration testing|Docker basics|Cloud deployment", ToolsAndPlatforms = "Visual Studio|SQL Server|GitHub|Postman|Swagger|Docker|Azure / Cloud Platforms", PracticalProjects = "E-commerce Platform|Bookstore with course-to-book recommendations|Hospital Management System|Online Job Portal", ExpectedOutcome = "You can independently build, test, and deploy a database-driven ASP.NET Core application.", RecommendedSemester = 6, CareerPathId = 1 },
        new() { Id = 9, CourseNumber = 9, Title = "Artificial Intelligence", PartName = "Part 2: AI, Machine Learning & Data Science", MainObjective = "Understand how computers can solve problems that require intelligent decision-making.", AcademyTopics = "Intelligent agents|BFS and DFS|A* search|Minimax|Knowledge representation|Expert systems|Genetic algorithms", OutsideAcademySkills = "Implement search algorithms|Build pathfinding visualizations|Game-tree search|Rule-based reasoning|Constraint-solving fundamentals|Optimization techniques", ToolsAndPlatforms = "Python|NumPy|NetworkX|Matplotlib|Jupyter Notebook", PracticalProjects = "AI Maze Solver|Tic-Tac-Toe AI|Pathfinding Visualizer|Rule-Based Information Assistant", ExpectedOutcome = "You can implement classical AI algorithms and explain how intelligent agents work.", RecommendedSemester = 6, CareerPathId = 2 },
        new() { Id = 10, CourseNumber = 10, Title = "Machine Learning", PartName = "Part 2: AI, Machine Learning & Data Science", MainObjective = "Train and evaluate machine learning models using real-world datasets.", AcademyTopics = "Linear Regression|Logistic Regression|Decision Trees|Random Forest|Naive Bayes|Support Vector Machines|K-Means|Model evaluation", OutsideAcademySkills = "Data cleaning and preprocessing|Missing-value handling|Feature engineering|Train, validation, and test splits|Cross-validation|Hyperparameter tuning|Overfitting and underfitting|Precision, recall, F1-score, ROC-AUC|Model comparison and interpretation|Basic model deployment", ToolsAndPlatforms = "NumPy|Pandas|Matplotlib|Seaborn|Scikit-learn|XGBoost|Jupyter Notebook|Kaggle (https://www.kaggle.com/)|Google Colab (https://colab.research.google.com/)|UCI ML Repository (https://archive.ics.uci.edu/)", PracticalProjects = "House Price Prediction|Student Performance Prediction|Flood Risk Prediction|Fake News Classification|Customer Churn Prediction", ExpectedOutcome = "You can take a raw dataset, preprocess it, train multiple models, evaluate them, and explain the results.", RecommendedSemester = 7, CareerPathId = 2 },
        new() { Id = 11, CourseNumber = 11, Title = "Natural Language Processing (NLP)", PartName = "Part 2: AI, Machine Learning & Data Science", MainObjective = "Build systems that process, analyze, and understand human language.", AcademyTopics = "Tokenization|Stemming and lemmatization|Bag of Words|TF-IDF|Word embeddings|RNN and LSTM|Transformers|Language models", OutsideAcademySkills = "Text preprocessing|Regular expressions|NLTK and spaCy|Word2Vec and GloVe|Text classification|PyTorch|Hugging Face Transformers|BERT and transformer models|Model fine-tuning|Evaluation metrics", ToolsAndPlatforms = "PyTorch|NLTK|spaCy|Hugging Face Learn (https://huggingface.co/learn)", PracticalProjects = "Fake News Detection|Sentiment Analysis|Customer Support Chatbot|Speech-to-Text Assistant|Text Summarization", ExpectedOutcome = "You can build practical text-processing and language-understanding applications.", RecommendedSemester = 7, CareerPathId = 2 },
        new() { Id = 12, CourseNumber = 12, Title = "Data Science", PartName = "Part 2: AI, Machine Learning & Data Science", MainObjective = "Extract useful information and insights from raw data.", AcademyTopics = "Data collection|Data cleaning|Statistics|Data visualization|Data preprocessing|Exploratory Data Analysis|Model evaluation", OutsideAcademySkills = "Collecting data from APIs|Handling missing values and outliers|Descriptive and inferential statistics|Feature engineering|Exploratory Data Analysis|Dashboard development|Communicating insights|SQL for data analysis", ToolsAndPlatforms = "Python|Pandas|NumPy|Excel|Power BI|Tableau|SQL|Jupyter Notebook", PracticalProjects = "Regional Job Market Analysis|Student Performance Dashboard|Flood Data Analysis|E-commerce Sales Analysis", ExpectedOutcome = "You can convert raw data into meaningful insights, reports, and dashboards.", RecommendedSemester = 7, CareerPathId = 3 },
        new() { Id = 13, CourseNumber = 13, Title = "Data Mining", PartName = "Part 2: AI, Machine Learning & Data Science", MainObjective = "Discover useful patterns, relationships, and trends in datasets.", AcademyTopics = "Association rules|Apriori|Clustering|Classification|Outlier detection|Frequent pattern mining", OutsideAcademySkills = "Market Basket Analysis|Customer segmentation|Recommendation systems|Fraud and anomaly detection|Pattern evaluation|Interpreting discovered patterns", ToolsAndPlatforms = "Python|Scikit-learn|MLxtend|Weka|SQL", PracticalProjects = "Market Basket Analysis|Customer Segmentation|Fraud Detection|Product Recommendation System", ExpectedOutcome = "You can discover patterns in datasets and explain their practical value.", RecommendedSemester = 7, CareerPathId = 3 },
        new() { Id = 14, CourseNumber = 14, Title = "Theory of Computation (TOC)", PartName = "Part 3: Theoretical Computer Science & Systems", MainObjective = "Understand the mathematical foundations and limits of computation.", AcademyTopics = "DFA and NFA|Regular expressions and regular languages|Context-Free Grammars|Pushdown Automata|Turing Machines|Decidability", OutsideAcademySkills = "Implement automata simulators|Apply regular expressions to practical problems|Build grammar-based parsers|Understand computational limits|Visualize state transitions", ToolsAndPlatforms = "JFLAP|Python|Graphviz", PracticalProjects = "DFA Simulator|Regular Expression Tester|Finite Automata Visualizer|Simple Grammar Parser", ExpectedOutcome = "You understand how languages and computational systems can be formally defined.", RecommendedSemester = 5, CareerPathId = 5 },
        new() { Id = 15, CourseNumber = 15, Title = "Compiler Design", PartName = "Part 3: Theoretical Computer Science & Systems", MainObjective = "Understand how programming languages are translated into executable instructions.", AcademyTopics = "Lexical analysis|Syntax analysis|Context-Free Grammars|Parse trees|Semantic analysis|Intermediate code|Code generation", OutsideAcademySkills = "Build a tokenizer|Create a parser|Generate an Abstract Syntax Tree|Implement basic type checking|Generate three-address code|Understand compiler errors and debugging", ToolsAndPlatforms = "Flex and Bison|ANTLR|Python|C++", PracticalProjects = "Simple Calculator Compiler|Mini Programming Language|Mathematical Expression Parser|Custom Syntax Checker", ExpectedOutcome = "You can understand and implement the basic stages of a compiler.", RecommendedSemester = 6, CareerPathId = 5 },
        new() { Id = 16, CourseNumber = 16, Title = "Network Security", PartName = "Part 3: Theoretical Computer Science & Systems", MainObjective = "Understand how to protect networks, systems, and information.", AcademyTopics = "Network protocols|Encryption|Authentication|Firewalls|Network attacks|Hashing|Digital signatures", OutsideAcademySkills = "Linux fundamentals|Packet analysis|Network scanning in authorized labs|Secure password storage|Threat modelling|Basic incident analysis|Security configuration|Defensive security practices", ToolsAndPlatforms = "Cisco Packet Tracer|Wireshark|Nmap|Linux|VirtualBox|OWASP ZAP", PracticalProjects = "Secure Login System|Network Traffic Analyzer|Firewall Configuration Lab|Authorized Vulnerability Assessment Report", ExpectedOutcome = "You can understand security concepts and perform basic defensive security assessments in authorized environments.", RecommendedSemester = 5, CareerPathId = 4 },
        new() { Id = 17, CourseNumber = 17, Title = "Software Quality and Testing (SQT)", PartName = "Part 3: Theoretical Computer Science & Systems", MainObjective = "Ensure software works correctly, reliably, and securely.", AcademyTopics = "Software testing|Black-box testing|White-box testing|Unit testing|Integration testing|System testing|Regression testing", OutsideAcademySkills = "Test-case design|Boundary-value analysis|Equivalence partitioning|Code coverage|Automated testing|API testing|End-to-end testing|Performance testing|Bug reporting and test documentation", ToolsAndPlatforms = "Selenium|Playwright|Postman|JMeter|GitHub Actions|SonarQube|xUnit / NUnit / pytest", PracticalProjects = "Test an e-commerce application|Create an automated login test suite|Test a REST API|Prepare a complete Software Test Plan", ExpectedOutcome = "You can design test cases, identify bugs, and automate software testing.", RecommendedSemester = 5, CareerPathId = 1 },
        new() { Id = 18, CourseNumber = 18, Title = "Research Methodology", PartName = "Part 4: Research & Computer Vision", MainObjective = "Become capable of conducting academic research and preparing a research paper.", AcademyTopics = "Research problems|Literature review|Research questions|Research methodology|Data collection|Statistical analysis|Referencing|Research writing", OutsideAcademySkills = "Identify research gaps|Formulate hypotheses|Search and organize academic papers|Compare existing methods|Design experiments|Collect or select datasets|Analyze results statistically|Write reproducible experiments|Prepare academic papers", ToolsAndPlatforms = "Google Scholar (https://scholar.google.com/)|Semantic Scholar (https://www.semanticscholar.org/)|IEEE Xplore (https://ieeexplore.ieee.org/)|ACM Digital Library (https://dl.acm.org/)|Mendeley|Zotero|Overleaf", PracticalProjects = "Select topic & review 15-20 papers|Prepare comparative literature review|Implement baseline & compare methods|Write paper & publish reproducible code", ExpectedOutcome = "You can prepare a research proposal, conduct experiments, and write an academic paper.", RecommendedSemester = 7, CareerPathId = 5 },
        new() { Id = 19, CourseNumber = 19, Title = "Computer Vision & Pattern Recognition (CVPR)", PartName = "Part 4: Research & Computer Vision", MainObjective = "Teach computers to understand images and visual information.", AcademyTopics = "Image classification|Feature extraction|Pattern recognition|Object detection|Image segmentation|Neural networks|Image processing", OutsideAcademySkills = "Image filters and transformations|OpenCV|Convolutional Neural Networks|PyTorch or TensorFlow|Object detection with YOLO|Image segmentation with U-Net|Dataset annotation|Model evaluation|Model deployment", ToolsAndPlatforms = "Python|OpenCV|PyTorch|TensorFlow|Ultralytics YOLO|Roboflow|Google Colab", PracticalProjects = "Face Mask Detection|Traffic Sign Recognition|Flood Damage Image Classification|Road Damage Detection|Sign Language Recognition", ExpectedOutcome = "You can train and deploy an image-processing or computer-vision model.", RecommendedSemester = 7, CareerPathId = 2 }
    ];

    public static List<EssentialSkill> GetDefaultEssentialSkills() =>
    [
        new() { Id = 1, DisplayOrder = 1, Title = "Digital Skills & Data Literacy", BulletPoints = "Word/Google Docs for professional reports and briefs|Excel/Google Sheets for calculations, data cleaning, and charts|PowerPoint/Google Slides for clear presentations|Tables, percentages, averages, and critical data interpretation|Responsible AI use: verify facts, protect privacy, never submit AI text as original research" },
        new() { Id = 2, DisplayOrder = 2, Title = "Communication & Presentation", BulletPoints = "Improve professional English and Bangla writing|Practice public speaking, presentations, and team collaboration|Write clear meeting notes and professional email etiquette|Explain technical, legal, financial, or clinical work to non-specialists" },
        new() { Id = 3, DisplayOrder = 3, Title = "Project, Portfolio & Career Skills", BulletPoints = "Build a strong CV and LinkedIn profile|Curate projects, lab reports, designs, writing, or case studies|Use Git/GitHub for code, or versioned folders with clear file naming|Join department clubs, case competitions, studios, debate, and research groups|Seek internships, industrial visits, supervised labs, and faculty research", ResourceUrl = "https://skills.github.com/" },
        new() { Id = 4, DisplayOrder = 4, Title = "Research & Critical Thinking", BulletPoints = "Read academic papers, statutes, standards, and official reports|Formulate research questions and evaluate evidence quality|Cite sources properly and explain study limitations|Keep clear records of methods, assumptions, and data—never fabricate results" },
        new() { Id = 5, DisplayOrder = 5, Title = "Department Tool Mastery & Weekly Practice", BulletPoints = "Master one core tool per subject instead of learning everything at once|Complete 2-4 week documented projects tied to current coursework|Document problem, objective, tools, methodology, evidence, and improvements|Follow qualified supervision for engineering safety, legal, clinical, or lab work" }
    ];

    public static List<SemesterPlan> GetDefaultSemesters() =>
    [
        new() { Id = 1, SemesterNumber = 1, AcademicFoundation = "Core foundations & university transition", ExtracurricularFocus = "Current course fundamentals|Professional documents & spreadsheets|Versioned folders or GitHub|Small 2-week starter project" },
        new() { Id = 2, SemesterNumber = 2, AcademicFoundation = "Core discipline concepts & quantitative reasoning", ExtracurricularFocus = "Structured problem-solving|Core department tool basics|Clear project documentation|Club or society participation" },
        new() { Id = 3, SemesterNumber = 3, AcademicFoundation = "Intermediate theory & analysis", ExtracurricularFocus = "Applied lab/studio/case exercises|Data literacy & charts|Mini-project tied to coursework|Peer feedback" },
        new() { Id = 4, SemesterNumber = 4, AcademicFoundation = "Core systems, methods & design", ExtracurricularFocus = "End-to-end 2-4 week project|Competitions, hackathons, moot court, or design challenges|Portfolio curation" },
        new() { Id = 5, SemesterNumber = 5, AcademicFoundation = "Applied engineering, management, media, or law", ExtracurricularFocus = "Industry-standard tools (CAD, LTspice, Revit, Power BI, SPSS, or web frameworks)|Team collaboration" },
        new() { Id = 6, SemesterNumber = 6, AcademicFoundation = "Specialization tracks & integrated projects", ExtracurricularFocus = "Cross-disciplinary projects|Presentations & technical/professional writing|Supervised lab or studio work" },
        new() { Id = 7, SemesterNumber = 7, AcademicFoundation = "Major electives & Research Methodology", ExtracurricularFocus = "Literature review & research gap|Capstone/thesis preparation|Data analysis & reproducible evidence" },
        new() { Id = 8, SemesterNumber = 8, AcademicFoundation = "Internship, thesis, or capstone portfolio", ExtracurricularFocus = "Complete portfolio review|CV & interview preparation|Internship or job applications|Final thesis or capstone presentation" }
    ];

    public static List<LearningResource> GetDefaultResources() =>
        DepartmentResourcesSeed.GetAllDefaultResources();

    public static List<ChecklistItem> GetDefaultChecklist(string? departmentCode = null)
    {
        var all = DepartmentChecklistSeed.GetAllDefaultChecklistItems();
        if (string.IsNullOrWhiteSpace(departmentCode))
        {
            return all;
        }

        return all
            .Where(i => i.DepartmentCode.Equals(departmentCode.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.DisplayOrder)
            .ToList();
    }
}
