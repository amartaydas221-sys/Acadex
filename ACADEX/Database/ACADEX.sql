-- ============================================================================
-- ACADEX - CSE Complete Extracurricular Learning Roadmap
-- SQL Server Management Studio (SSMS) Database & Seed Script
-- File: ACADEX.sql | Database: ACADEXDb
-- ============================================================================

IF DB_ID(N'ACADEXDb') IS NULL
BEGIN
    CREATE DATABASE ACADEXDb;
END
GO

USE ACADEXDb;
GO

-- Drop tables in dependency order if re-running from scratch
IF OBJECT_ID(N'dbo.InternshipApplications', N'U') IS NOT NULL DROP TABLE dbo.InternshipApplications;
IF OBJECT_ID(N'dbo.InternshipVacancies', N'U') IS NOT NULL DROP TABLE dbo.InternshipVacancies;
IF OBJECT_ID(N'dbo.Companies', N'U') IS NOT NULL DROP TABLE dbo.Companies;
IF OBJECT_ID(N'dbo.GraduateSubscriptions', N'U') IS NOT NULL DROP TABLE dbo.GraduateSubscriptions;
IF OBJECT_ID(N'dbo.DepartmentTracks', N'U') IS NOT NULL DROP TABLE dbo.DepartmentTracks;
IF OBJECT_ID(N'dbo.Departments', N'U') IS NOT NULL DROP TABLE dbo.Departments;
IF OBJECT_ID(N'dbo.ChecklistItems', N'U') IS NOT NULL DROP TABLE dbo.ChecklistItems;
IF OBJECT_ID(N'dbo.CseCourses', N'U') IS NOT NULL DROP TABLE dbo.CseCourses;
IF OBJECT_ID(N'dbo.EssentialSkills', N'U') IS NOT NULL DROP TABLE dbo.EssentialSkills;
IF OBJECT_ID(N'dbo.SemesterPlans', N'U') IS NOT NULL DROP TABLE dbo.SemesterPlans;
IF OBJECT_ID(N'dbo.LearningResources', N'U') IS NOT NULL DROP TABLE dbo.LearningResources;
IF OBJECT_ID(N'dbo.RoadmapRequests', N'U') IS NOT NULL DROP TABLE dbo.RoadmapRequests;
IF OBJECT_ID(N'dbo.SkillBreakdowns', N'U') IS NOT NULL DROP TABLE dbo.SkillBreakdowns;
IF OBJECT_ID(N'dbo.RoadmapMilestones', N'U') IS NOT NULL DROP TABLE dbo.RoadmapMilestones;
IF OBJECT_ID(N'dbo.Students', N'U') IS NOT NULL DROP TABLE dbo.Students;
IF OBJECT_ID(N'dbo.CareerPaths', N'U') IS NOT NULL DROP TABLE dbo.CareerPaths;
GO

-- 1. CareerPaths (Part 6: Course-to-Career Learning Map)
CREATE TABLE dbo.CareerPaths (
    Id                   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Title                NVARCHAR(120)     NOT NULL,
    Slug                 NVARCHAR(120)     NOT NULL UNIQUE,
    Category             NVARCHAR(80)      NOT NULL,
    Description          NVARCHAR(500)     NOT NULL,
    MatchBaselinePercent INT               NOT NULL CONSTRAINT DF_CareerPaths_Match DEFAULT (85),
    RelevantCourses      NVARCHAR(400)     NOT NULL CONSTRAINT DF_CareerPaths_Courses DEFAULT (N''),
    AdditionalLearning   NVARCHAR(400)     NOT NULL CONSTRAINT DF_CareerPaths_Extra DEFAULT (N''),
    PortfolioTarget      NVARCHAR(250)     NOT NULL CONSTRAINT DF_CareerPaths_Portfolio DEFAULT (N''),
    IsActive             BIT               NOT NULL CONSTRAINT DF_CareerPaths_Active DEFAULT (1),
    CreatedAt            DATETIME2         NOT NULL CONSTRAINT DF_CareerPaths_Created DEFAULT (SYSUTCDATETIME())
);
GO

-- 2. Students
CREATE TABLE dbo.Students (
    Id                     INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName               NVARCHAR(120)     NOT NULL,
    FirstName              NVARCHAR(60)      NOT NULL,
    Email                  NVARCHAR(160)     NOT NULL UNIQUE,
    Initials               NVARCHAR(4)       NOT NULL,
    AvatarBgHex            NVARCHAR(12)      NOT NULL CONSTRAINT DF_Students_Bg DEFAULT ('#FDE4CF'),
    AvatarTextHex          NVARCHAR(12)      NOT NULL CONSTRAINT DF_Students_Text DEFAULT ('#B45309'),
    CareerPathId           INT               NOT NULL,
    CareerMatchPercent     INT               NOT NULL CONSTRAINT DF_Students_Match DEFAULT (0),
    WeeklyProgressPercent  INT               NOT NULL CONSTRAINT DF_Students_Weekly DEFAULT (0),
    LearningStreakDays     INT               NOT NULL CONSTRAINT DF_Students_Streak DEFAULT (0),
    SkillScore             INT               NOT NULL CONSTRAINT DF_Students_Score DEFAULT (0),
    SkillScoreDeltaPercent INT               NOT NULL CONSTRAINT DF_Students_Delta DEFAULT (0),
    CreatedAt              DATETIME2         NOT NULL CONSTRAINT DF_Students_Created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Students_CareerPaths FOREIGN KEY (CareerPathId) REFERENCES dbo.CareerPaths(Id)
);
GO

-- 3. RoadmapMilestones
CREATE TABLE dbo.RoadmapMilestones (
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId       INT               NOT NULL,
    StepOrder       INT               NOT NULL,
    Title           NVARCHAR(150)     NOT NULL,
    Description     NVARCHAR(400)     NULL,
    ProgressPercent INT               NOT NULL CONSTRAINT DF_Milestones_Progress DEFAULT (0),
    IsCompleted     BIT               NOT NULL CONSTRAINT DF_Milestones_Completed DEFAULT (0),
    EstimatedHours  INT               NOT NULL CONSTRAINT DF_Milestones_Hours DEFAULT (20),
    CONSTRAINT FK_RoadmapMilestones_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(Id) ON DELETE CASCADE
);
GO

-- 4. SkillBreakdowns
CREATE TABLE dbo.SkillBreakdowns (
    Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId          INT               NOT NULL,
    SkillName          NVARCHAR(100)     NOT NULL,
    ProficiencyPercent INT               NOT NULL,
    BarColorHex        NVARCHAR(12)      NOT NULL,
    DisplayOrder       INT               NOT NULL,
    CONSTRAINT FK_SkillBreakdowns_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(Id) ON DELETE CASCADE
);
GO

-- 5. RoadmapRequests
CREATE TABLE dbo.RoadmapRequests (
    Id                 INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentName        NVARCHAR(120)     NOT NULL,
    Email              NVARCHAR(160)     NOT NULL,
    CurrentMajor       NVARCHAR(120)     NOT NULL,
    AcademicYear       NVARCHAR(60)      NOT NULL,
    TargetCareerPathId INT               NOT NULL,
    Notes              NVARCHAR(500)     NULL,
    CreatedAt          DATETIME2         NOT NULL CONSTRAINT DF_RoadmapRequests_Created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_RoadmapRequests_CareerPaths FOREIGN KEY (TargetCareerPathId) REFERENCES dbo.CareerPaths(Id)
);
GO

-- 6. CseCourses (Parts 1-4: 19 Courses)
CREATE TABLE dbo.CseCourses (
    Id                   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CourseNumber         INT               NOT NULL,
    Title                NVARCHAR(120)     NOT NULL,
    PartName             NVARCHAR(120)     NOT NULL,
    MainObjective        NVARCHAR(300)     NOT NULL,
    AcademyTopics        NVARCHAR(MAX)     NOT NULL,
    OutsideAcademySkills NVARCHAR(MAX)     NOT NULL,
    ToolsAndPlatforms    NVARCHAR(MAX)     NOT NULL,
    PracticalProjects    NVARCHAR(MAX)     NOT NULL,
    ExpectedOutcome      NVARCHAR(400)     NOT NULL,
    RecommendedSemester  INT               NOT NULL,
    CareerPathId         INT               NULL,
    CONSTRAINT FK_CseCourses_CareerPaths FOREIGN KEY (CareerPathId) REFERENCES dbo.CareerPaths(Id)
);
GO

-- 7. EssentialSkills (Part 5)
CREATE TABLE dbo.EssentialSkills (
    Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DisplayOrder INT               NOT NULL,
    Title        NVARCHAR(100)     NOT NULL,
    BulletPoints NVARCHAR(MAX)     NOT NULL,
    ResourceUrl  NVARCHAR(260)     NULL
);
GO

-- 8. SemesterPlans (Part 7: Eight-Semester Progression)
CREATE TABLE dbo.SemesterPlans (
    Id                   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    SemesterNumber       INT               NOT NULL,
    AcademicFoundation   NVARCHAR(160)     NOT NULL,
    ExtracurricularFocus NVARCHAR(MAX)     NOT NULL
);
GO

-- 9. LearningResources (Part 8)
CREATE TABLE dbo.LearningResources (
    Id           INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DisplayOrder INT               NOT NULL,
    Category     NVARCHAR(100)     NOT NULL,
    PlatformName NVARCHAR(120)     NOT NULL,
    Url          NVARCHAR(300)     NOT NULL
);
GO

-- 10. ChecklistItems (Graduation Readiness Checklist per Department)
CREATE TABLE dbo.ChecklistItems (
    Id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    StudentId      INT               NOT NULL,
    DepartmentCode NVARCHAR(20)      NOT NULL CONSTRAINT DF_Checklist_Dept DEFAULT (N'CSE'),
    Category       NVARCHAR(100)     NOT NULL,
    Title          NVARCHAR(240)     NOT NULL,
    IsCompleted    BIT               NOT NULL CONSTRAINT DF_Checklist_Completed DEFAULT (0),
    DisplayOrder   INT               NOT NULL,
    CONSTRAINT FK_ChecklistItems_Students FOREIGN KEY (StudentId) REFERENCES dbo.Students(Id) ON DELETE CASCADE
);
GO

-- ============================================================================
-- Seed CareerPaths (Part 6)
-- ============================================================================
INSERT INTO dbo.CareerPaths (Title, Slug, Category, Description, MatchBaselinePercent, RelevantCourses, AdditionalLearning, PortfolioTarget)
VALUES
    (N'Software Engineering / Full-Stack', N'software-engineering-fullstack', N'Software Engineering',
     N'Build scalable end-to-end web applications combining modern frontends, REST APIs, databases, and automated testing.', 92,
     N'C++, Data Structures, Algorithms, C#, Database, Web Technology, Advanced Web Technology, ASP.NET Core MVC, SQT',
     N'React or modern frontend framework, REST APIs, Git & GitHub, Docker, SQL optimization, cloud deployment, software architecture & testing',
     N'3-4 complete full-stack applications'),

    (N'AI / Machine Learning Engineering', N'ai-ml-engineering', N'AI & Machine Learning',
     N'Train, evaluate, and deploy machine learning, NLP, and computer vision models on real-world datasets.', 89,
     N'Programming, Algorithms, Artificial Intelligence, Machine Learning, NLP, Data Science, CVPR, Data Mining',
     N'Python, PyTorch, TensorFlow, Hugging Face, model deployment, MLOps fundamentals',
     N'3-4 complete AI/ML projects'),

    (N'Data Science / Data Analyst', N'data-science-analyst', N'Data & Analytics',
     N'Convert raw datasets into actionable insights, statistical analyses, and interactive executive dashboards.', 86,
     N'Database Management System, Statistics, Machine Learning, Data Science, Data Mining',
     N'Advanced SQL, Excel, Power BI, Tableau, Python analytics, statistical interpretation',
     N'3 data-analysis projects and 2 interactive dashboards'),

    (N'Cybersecurity', N'cybersecurity', N'Security & Systems',
     N'Protect networks, systems, and web applications through defensive architecture, analysis, and authorized labs.', 84,
     N'Programming, Algorithms, Computer Networks, Network Security, Database, Operating Systems',
     N'Linux, networking fundamentals, ethical hacking basics, authorized security labs, incident analysis, defensive security',
     N'Security lab reports and defensive security projects'),

    (N'Research / Higher Studies', N'research-higher-studies', N'Academic Research',
     N'Conduct systematic literature reviews, reproducible experiments, statistical analysis, and publishable papers.', 82,
     N'Research Methodology, Statistics, Domain Electives across CSE, EEE, English, Law, or Pharmacy',
     N'Literature review, experimental design, academic writing, reproducible research, statistical analysis',
     N'A research paper, reproducible experiments, and a well-documented research repository'),

    (N'Embedded Systems, Power & Control (EEE)', N'eee-embedded-power', N'EEE & Hardware',
     N'Design electrical circuits, PCBs, embedded firmware, power systems, and renewable energy prototypes.', 90,
     N'Circuit Analysis, Electronics, Digital Logic, Electrical Machines, Power Systems, Control Systems, Microcontrollers',
     N'LTspice, KiCad, MATLAB/Simulink, Arduino/ESP32, ETAP, PVsyst, lab safety protocols',
     N'Circuit simulations, PCB layouts, microcontroller code, and measured lab demonstrations'),

    (N'Operations, Supply Chain & Quality (IPE)', N'ipe-operations-quality', N'Industrial & Production',
     N'Optimize manufacturing systems, logistics, Six Sigma quality, and Industry 4.0 analytics.', 88,
     N'Engineering Drawing/CAD, Manufacturing Processes, Operations Research, Production Planning, Quality & Six Sigma, Supply Chain',
     N'AutoCAD, SolidWorks, Excel Solver, Python PuLP, Minitab, Power BI, SimPy',
     N'Process-improvement case study, optimization model, CAD assembly, and KPI dashboard'),

    (N'Finance, Marketing & Business Analytics (BBA)', N'bba-finance-marketing-analytics', N'Business & Management',
     N'Build financial models, consumer marketing strategies, KPI dashboards, and validated venture plans.', 87,
     N'Financial & Cost Accounting, Corporate Finance, Marketing Management, Business Statistics, Economics, Strategy',
     N'Excel financial modeling, Power BI, SPSS, Google Trends, Canva, Business Model Canvas',
     N'Financial model, Power BI dashboard, market research report, and business pitch deck'),

    (N'Journalism, Media, PR & Communications (MMC / English)', N'media-communications-english', N'Media & Humanities',
     N'Produce multimedia journalism, video/audio stories, PR campaigns, translations, and editorial publications.', 86,
     N'News Writing, Media Ethics, Video & Audio Production, PR, Academic Writing, Linguistics, Translation, Editing',
     N'DaVinci Resolve, Audacity, Lightroom, WordPress, Datawrapper, Zotero, AntConc',
     N'Published articles, video/podcast showreel, PR campaign plan, and writing/translation samples'),

    (N'Architecture, BIM & Urban Design (ARCH)', N'architecture-bim-urban', N'Design & Built Environment',
     N'Deliver climate-responsive architectural concepts, coordinated BIM models, and urban public-space studies.', 89,
     N'Design Studio, Architectural Graphics, Materials & Construction, Structures, Environmental Design, Urban Design, BIM',
     N'AutoCAD, Revit, SketchUp, Rhino, Blender, Enscape, Climate Consultant, QGIS',
     N'Process sketches, coordinated drawing sets, 3D BIM models, renderings, and curated design boards'),

    (N'Legal Practice, Compliance & Advocacy (LLB)', N'llb-legal-advocacy', N'Law & Policy',
     N'Develop legal research, contract drafting, statutory interpretation, moot court advocacy, and compliance skills.', 85,
     N'Legal Method, Constitutional Law, Contract Law, Criminal Law, Evidence, Property Law, Corporate Law, Moot Court',
     N'Official statute portals, case briefing, legal drafting, moot memorials, client interviewing',
     N'Verified legal research memos, case briefs, moot court memorials, and drafting samples'),

    (N'Pharmaceutical QA, Clinical & Research (Pharmacy)', N'pharmacy-qa-clinical-research', N'Pharmacy & Healthcare',
     N'Build competencies in formulation analysis, GMP/QA documentation, pharmacovigilance, and biostatistics.', 88,
     N'Pharmaceutics, Medicinal Chemistry, Pharmacology, Pharmacokinetics, Analysis, Clinical Pharmacy, QA & Regulatory Affairs',
     N'PubMed, PubChem, GMP/ICH guidelines, Excel/SPSS/R biostatistics, supervised lab instrumentation',
     N'Literature reviews, SOP & deviation exercises, PK/stability data analysis, and research posters');
GO

-- ============================================================================
-- Seed Students (Amartay Das, Emon, Sajid)
-- ============================================================================
INSERT INTO dbo.Students (
    FullName, FirstName, Email, Initials, AvatarBgHex, AvatarTextHex,
    CareerPathId, CareerMatchPercent, WeeklyProgressPercent, LearningStreakDays,
    SkillScore, SkillScoreDeltaPercent
)
VALUES
    (N'Amartay Das', N'Amartay', N'amartay@acadex.edu', N'AD', N'#FDE4CF', N'#B45309', 1, 92, 68, 12, 74, 12),
    (N'Emon',        N'Emon',    N'emon@acadex.edu',    N'EM', N'#DBEAFE', N'#1D4ED8', 2, 88, 75, 9,  79, 10),
    (N'Sajid',       N'Sajid',   N'sajid@acadex.edu',   N'SJ', N'#EDE9FE', N'#6D28D9', 4, 84, 54, 6,  68, 8);
GO

DECLARE @PrimaryStudentId INT = (SELECT Id FROM dbo.Students WHERE Email = N'amartay@acadex.edu');

INSERT INTO dbo.RoadmapMilestones (StudentId, StepOrder, Title, Description, ProgressPercent, IsCompleted, EstimatedHours)
VALUES
    (@PrimaryStudentId, 1, N'JavaScript Foundations', N'Core ES6+, async/await, DOM APIs, and problem-solving patterns.', 100, 1, 24),
    (@PrimaryStudentId, 2, N'React Development',      N'Component architecture, hooks, state management, and routing.',  60,  0, 32),
    (@PrimaryStudentId, 3, N'Backend & APIs',         N'RESTful endpoints, SQL Server persistence, and auth flows.',     0,   0, 28);

INSERT INTO dbo.SkillBreakdowns (StudentId, SkillName, ProficiencyPercent, BarColorHex, DisplayOrder)
VALUES
    (@PrimaryStudentId, N'Programming & DSA',    82, N'#10B981', 1),
    (@PrimaryStudentId, N'Web & ASP.NET Core',   64, N'#8B5CF6', 2),
    (@PrimaryStudentId, N'SQL & System Design',  76, N'#F59E0B', 3);
GO

-- ============================================================================
-- Seed 19 CSE Courses (Parts 1-4)
-- ============================================================================
INSERT INTO dbo.CseCourses (CourseNumber, Title, PartName, MainObjective, AcademyTopics, OutsideAcademySkills, ToolsAndPlatforms, PracticalProjects, ExpectedOutcome, RecommendedSemester, CareerPathId)
VALUES
(1, N'C++ Programming', N'Part 1: Programming & Software Development',
 N'Become comfortable writing programs independently and solving logical problems.',
 N'Variables, data types, loops, functions|Arrays and strings|Pointers and references|Classes and objects|Inheritance and polymorphism|File handling|Standard Template Library (STL)',
 N'Problem-solving fundamentals|Memory management|OOP practice|Debugging and code tracing|STL: vector, string, map, unordered_map, set, stack, queue, priority_queue|Sorting and searching functions|Basic time and space complexity',
 N'HackerRank (https://www.hackerrank.com/)|Codeforces (https://codeforces.com/)|CSES Problem Set (https://cses.fi/problemset/)|LearnCpp (https://www.learncpp.com/)|Exercism (https://exercism.org/)',
 N'Student Management System|Banking Management System|Library Management System',
 N'You can independently write, debug, and explain C++ programs.', 1, 1),

(2, N'Data Structures', N'Part 1: Programming & Software Development',
 N'Understand how data is stored, accessed, and managed efficiently.',
 N'Arrays|Linked Lists|Stacks|Queues|Trees and Binary Search Trees|Heaps|Hash Tables|Graphs',
 N'Two-pointer technique|Sliding window|Linked-list reversal and cycle detection|Monotonic stack|Circular queue and deque|Tree traversal: preorder, inorder, postorder, level order|Heap and priority queue applications|Hashing and collision concepts|Graph representation, BFS, and DFS|Time and space complexity analysis',
 N'LeetCode (https://leetcode.com/)|GeeksforGeeks (https://www.geeksforgeeks.org/)|VisuAlgo (https://visualgo.net/)|NeetCode (https://neetcode.io/)',
 N'Implement major data structures from scratch|Solve 10-20 problems per major data structure|Visualize how each structure works|Compare time and space complexity of alternatives',
 N'You can select an appropriate data structure for a programming problem.', 3, 1),

(3, N'Algorithms', N'Part 1: Programming & Software Development',
 N'Learn to solve problems correctly and efficiently.',
 N'Searching|Sorting|Recursion|Greedy algorithms|Divide and conquer|Dynamic programming|Graph algorithms',
 N'Binary-search patterns|Backtracking|Interval and scheduling problems|Divide-and-conquer problem solving|1D and 2D dynamic programming|BFS and DFS applications|Dijkstra shortest-path algorithm|Minimum spanning tree|Complexity analysis and optimization',
 N'Codeforces (https://codeforces.com/)|LeetCode (https://leetcode.com/)|AtCoder (https://atcoder.jp/)|CSES Problem Set (https://cses.fi/problemset/)',
 N'Build towards 150-200 understood problems|Participate in 2+ contests per month|Keep a notebook of mistakes and patterns|Revisit unsolved problems independently',
 N'You can solve unfamiliar programming problems and explain why your solution works.', 4, 1),

(4, N'Web Technology', N'Part 1: Programming & Software Development',
 N'Become capable of building responsive and accessible frontend websites.',
 N'HTML|CSS|JavaScript|Forms|Bootstrap',
 N'Semantic HTML and accessibility|CSS Flexbox and Grid|Responsive design|JavaScript DOM manipulation|Modern JavaScript (ES6+)|Promises and async/await|Form validation|Browser Developer Tools|Git and GitHub|React fundamentals|TypeScript basics|Figma basics',
 N'freeCodeCamp (https://www.freecodecamp.org/)|Frontend Mentor (https://www.frontendmentor.io/)|MDN Web Docs (https://developer.mozilla.org/)',
 N'Personal portfolio website|University student portal frontend|E-commerce frontend|Weather dashboard using an API',
 N'You can build responsive frontend applications rather than only static HTML pages.', 6, 1),

(5, N'C# Programming', N'Part 1: Programming & Software Development',
 N'Become proficient in modern C# and object-oriented application development.',
 N'C# syntax|OOP|Collections|Exception handling|LINQ|File handling|Delegates and events|Asynchronous programming',
 N'Modern C# features|SOLID principles|List, Dictionary, and HashSet|Logging and debugging|LINQ for practical data queries|JSON serialization|Tasks and async/await|.NET CLI|NuGet packages|Dependency Injection|Entity Framework Core|Unit testing with xUnit or NUnit',
 N'Microsoft .NET Documentation (https://learn.microsoft.com/en-us/dotnet/)',
 N'Inventory Management System|Banking Application|Employee Management System',
 N'You can write maintainable C# applications and understand the .NET ecosystem.', 2, 1),

(6, N'Database Management System', N'Part 1: Programming & Software Development',
 N'Design, query, and manage real-world relational databases.',
 N'ER diagrams|Normalization|SQL queries|Joins|Primary and foreign keys|Transactions|Views|Stored procedures and triggers',
 N'Real-world database design|Complex joins and subqueries|Indexes and query optimization|Referential integrity|ACID properties|Database backup and recovery|Transactions and concurrency basics|Practical database security',
 N'SQL Server Management Studio|MySQL Workbench|phpMyAdmin|PostgreSQL|MongoDB|SQLBolt (https://sqlbolt.com/)|HackerRank SQL (https://www.hackerrank.com/domains/sql)|LeetCode Database (https://leetcode.com/problemset/database/)',
 N'Hospital Management Database|University Management Database|E-commerce Database',
 N'You can design a normalized database and write complex queries for applications.', 3, 3),

(7, N'Advanced Web Technology', N'Part 1: Programming & Software Development',
 N'Move from static websites to full-stack applications.',
 N'Full-stack architecture|Backend integration|Session & token flows',
 N'React or modern frontend framework|REST API integration|HTTP methods and status codes|JSON data handling|Authentication and authorization|JWT and session management|State management|API testing with Postman|Deployment and hosting|Git branching and team collaboration|Basic security practices',
 N'Postman|Git & GitHub|Modern Frontend Frameworks',
 N'Job Portal|Online Learning Platform|E-commerce Application|Appointment Booking System',
 N'You can connect frontend applications to backend services and work with APIs.', 6, 1),

(8, N'ASP.NET Core MVC', N'Part 1: Programming & Software Development',
 N'Become capable of building complete database-driven .NET web applications.',
 N'MVC architecture|Controllers|Models|Views|Razor and Tag Helpers|Entity Framework Core|CRUD operations|Authentication|Validation',
 N'REST API development|DTOs and ViewModels|Clean Architecture fundamentals|Advanced Entity Framework Core|ASP.NET Core Identity|Role-based authorization|Pagination, sorting, and filtering|Dependency Injection|Logging and exception handling|Swagger/OpenAPI|Unit and integration testing|Docker basics|Cloud deployment',
 N'Visual Studio|SQL Server|GitHub|Postman|Swagger|Docker|Azure / Cloud Platforms',
 N'E-commerce Platform|Bookstore with course-to-book recommendations|Hospital Management System|Online Job Portal',
 N'You can independently build, test, and deploy a database-driven ASP.NET Core application.', 6, 1),

(9, N'Artificial Intelligence', N'Part 2: AI, Machine Learning & Data Science',
 N'Understand how computers can solve problems that require intelligent decision-making.',
 N'Intelligent agents|BFS and DFS|A* search|Minimax|Knowledge representation|Expert systems|Genetic algorithms',
 N'Implement search algorithms|Build pathfinding visualizations|Game-tree search|Rule-based reasoning|Constraint-solving fundamentals|Optimization techniques',
 N'Python|NumPy|NetworkX|Matplotlib|Jupyter Notebook',
 N'AI Maze Solver|Tic-Tac-Toe AI|Pathfinding Visualizer|Rule-Based Information Assistant',
 N'You can implement classical AI algorithms and explain how intelligent agents work.', 6, 2),

(10, N'Machine Learning', N'Part 2: AI, Machine Learning & Data Science',
 N'Train and evaluate machine learning models using real-world datasets.',
 N'Linear Regression|Logistic Regression|Decision Trees|Random Forest|Naive Bayes|Support Vector Machines|K-Means|Model evaluation',
 N'Data cleaning and preprocessing|Missing-value handling|Feature engineering|Train, validation, and test splits|Cross-validation|Hyperparameter tuning|Overfitting and underfitting|Precision, recall, F1-score, ROC-AUC|Model comparison and interpretation|Basic model deployment',
 N'NumPy|Pandas|Matplotlib|Seaborn|Scikit-learn|XGBoost|Jupyter Notebook|Kaggle (https://www.kaggle.com/)|Google Colab (https://colab.research.google.com/)|UCI ML Repository (https://archive.ics.uci.edu/)',
 N'House Price Prediction|Student Performance Prediction|Flood Risk Prediction|Fake News Classification|Customer Churn Prediction',
 N'You can take a raw dataset, preprocess it, train multiple models, evaluate them, and explain the results.', 7, 2),

(11, N'Natural Language Processing (NLP)', N'Part 2: AI, Machine Learning & Data Science',
 N'Build systems that process, analyze, and understand human language.',
 N'Tokenization|Stemming and lemmatization|Bag of Words|TF-IDF|Word embeddings|RNN and LSTM|Transformers|Language models',
 N'Text preprocessing|Regular expressions|NLTK and spaCy|Word2Vec and GloVe|Text classification|PyTorch|Hugging Face Transformers|BERT and transformer models|Model fine-tuning|Evaluation metrics',
 N'PyTorch|NLTK|spaCy|Hugging Face Learn (https://huggingface.co/learn)',
 N'Fake News Detection|Sentiment Analysis|Customer Support Chatbot|Speech-to-Text Assistant|Text Summarization',
 N'You can build practical text-processing and language-understanding applications.', 7, 2),

(12, N'Data Science', N'Part 2: AI, Machine Learning & Data Science',
 N'Extract useful information and insights from raw data.',
 N'Data collection|Data cleaning|Statistics|Data visualization|Data preprocessing|Exploratory Data Analysis|Model evaluation',
 N'Collecting data from APIs|Handling missing values and outliers|Descriptive and inferential statistics|Feature engineering|Exploratory Data Analysis|Dashboard development|Communicating insights|SQL for data analysis',
 N'Python|Pandas|NumPy|Excel|Power BI|Tableau|SQL|Jupyter Notebook',
 N'Regional Job Market Analysis|Student Performance Dashboard|Flood Data Analysis|E-commerce Sales Analysis',
 N'You can convert raw data into meaningful insights, reports, and dashboards.', 7, 3),

(13, N'Data Mining', N'Part 2: AI, Machine Learning & Data Science',
 N'Discover useful patterns, relationships, and trends in datasets.',
 N'Association rules|Apriori|Clustering|Classification|Outlier detection|Frequent pattern mining',
 N'Market Basket Analysis|Customer segmentation|Recommendation systems|Fraud and anomaly detection|Pattern evaluation|Interpreting discovered patterns',
 N'Python|Scikit-learn|MLxtend|Weka|SQL',
 N'Market Basket Analysis|Customer Segmentation|Fraud Detection|Product Recommendation System',
 N'You can discover patterns in datasets and explain their practical value.', 7, 3),

(14, N'Theory of Computation (TOC)', N'Part 3: Theoretical Computer Science & Systems',
 N'Understand the mathematical foundations and limits of computation.',
 N'DFA and NFA|Regular expressions and regular languages|Context-Free Grammars|Pushdown Automata|Turing Machines|Decidability',
 N'Implement automata simulators|Apply regular expressions to practical problems|Build grammar-based parsers|Understand computational limits|Visualize state transitions',
 N'JFLAP|Python|Graphviz',
 N'DFA Simulator|Regular Expression Tester|Finite Automata Visualizer|Simple Grammar Parser',
 N'You understand how languages and computational systems can be formally defined.', 5, 5),

(15, N'Compiler Design', N'Part 3: Theoretical Computer Science & Systems',
 N'Understand how programming languages are translated into executable instructions.',
 N'Lexical analysis|Syntax analysis|Context-Free Grammars|Parse trees|Semantic analysis|Intermediate code|Code generation',
 N'Build a tokenizer|Create a parser|Generate an Abstract Syntax Tree|Implement basic type checking|Generate three-address code|Understand compiler errors and debugging',
 N'Flex and Bison|ANTLR|Python|C++',
 N'Simple Calculator Compiler|Mini Programming Language|Mathematical Expression Parser|Custom Syntax Checker',
 N'You can understand and implement the basic stages of a compiler.', 6, 5),

(16, N'Network Security', N'Part 3: Theoretical Computer Science & Systems',
 N'Understand how to protect networks, systems, and information.',
 N'Network protocols|Encryption|Authentication|Firewalls|Network attacks|Hashing|Digital signatures',
 N'Linux fundamentals|Packet analysis|Network scanning in authorized labs|Secure password storage|Threat modelling|Basic incident analysis|Security configuration|Defensive security practices',
 N'Cisco Packet Tracer|Wireshark|Nmap|Linux|VirtualBox|OWASP ZAP',
 N'Secure Login System|Network Traffic Analyzer|Firewall Configuration Lab|Authorized Vulnerability Assessment Report',
 N'You can understand security concepts and perform basic defensive security assessments in authorized environments.', 5, 4),

(17, N'Software Quality and Testing (SQT)', N'Part 3: Theoretical Computer Science & Systems',
 N'Ensure software works correctly, reliably, and securely.',
 N'Software testing|Black-box testing|White-box testing|Unit testing|Integration testing|System testing|Regression testing',
 N'Test-case design|Boundary-value analysis|Equivalence partitioning|Code coverage|Automated testing|API testing|End-to-end testing|Performance testing|Bug reporting and test documentation',
 N'Selenium|Playwright|Postman|JMeter|GitHub Actions|SonarQube|xUnit / NUnit / pytest',
 N'Test an e-commerce application|Create an automated login test suite|Test a REST API|Prepare a complete Software Test Plan',
 N'You can design test cases, identify bugs, and automate software testing.', 5, 1),

(18, N'Research Methodology', N'Part 4: Research & Computer Vision',
 N'Become capable of conducting academic research and preparing a research paper.',
 N'Research problems|Literature review|Research questions|Research methodology|Data collection|Statistical analysis|Referencing|Research writing',
 N'Identify research gaps|Formulate hypotheses|Search and organize academic papers|Compare existing methods|Design experiments|Collect or select datasets|Analyze results statistically|Write reproducible experiments|Prepare academic papers',
 N'Google Scholar (https://scholar.google.com/)|Semantic Scholar (https://www.semanticscholar.org/)|IEEE Xplore (https://ieeexplore.ieee.org/)|ACM Digital Library (https://dl.acm.org/)|Mendeley|Zotero|Overleaf',
 N'Select topic & review 15-20 papers|Prepare comparative literature review|Implement baseline & compare methods|Write paper & publish reproducible code',
 N'You can prepare a research proposal, conduct experiments, and write an academic paper.', 7, 5),

(19, N'Computer Vision & Pattern Recognition (CVPR)', N'Part 4: Research & Computer Vision',
 N'Teach computers to understand images and visual information.',
 N'Image classification|Feature extraction|Pattern recognition|Object detection|Image segmentation|Neural networks|Image processing',
 N'Image filters and transformations|OpenCV|Convolutional Neural Networks|PyTorch or TensorFlow|Object detection with YOLO|Image segmentation with U-Net|Dataset annotation|Model evaluation|Model deployment',
 N'Python|OpenCV|PyTorch|TensorFlow|Ultralytics YOLO|Roboflow|Google Colab',
 N'Face Mask Detection|Traffic Sign Recognition|Flood Damage Image Classification|Road Damage Detection|Sign Language Recognition',
 N'You can train and deploy an image-processing or computer-vision model.', 7, 2);
GO

-- ============================================================================
-- Seed Essential Skills (Shared Across All Departments)
-- ============================================================================
INSERT INTO dbo.EssentialSkills (DisplayOrder, Title, BulletPoints, ResourceUrl)
VALUES
    (1, N'Digital Skills & Data Literacy', N'Word/Google Docs for professional reports and briefs|Excel/Google Sheets for calculations, data cleaning, and charts|PowerPoint/Google Slides for clear presentations|Tables, percentages, averages, and critical data interpretation|Responsible AI use: verify facts, protect privacy, never submit AI text as original research', NULL),
    (2, N'Communication & Presentation', N'Improve professional English and Bangla writing|Practice public speaking, presentations, and team collaboration|Write clear meeting notes and professional email etiquette|Explain technical, legal, financial, or clinical work to non-specialists', NULL),
    (3, N'Project, Portfolio & Career Skills', N'Build a strong CV and LinkedIn profile|Curate projects, lab reports, designs, writing, or case studies|Use Git/GitHub for code, or versioned folders with clear file naming|Join department clubs, case competitions, studios, debate, and research groups|Seek internships, industrial visits, supervised labs, and faculty research', N'https://skills.github.com/'),
    (4, N'Research & Critical Thinking', N'Read academic papers, statutes, standards, and official reports|Formulate research questions and evaluate evidence quality|Cite sources properly and explain study limitations|Keep clear records of methods, assumptions, and data—never fabricate results', NULL),
    (5, N'Department Tool Mastery & Weekly Practice', N'Master one core tool per subject instead of learning everything at once|Complete 2-4 week documented projects tied to current coursework|Document problem, objective, tools, methodology, evidence, and improvements|Follow qualified supervision for engineering safety, legal, clinical, or lab work', NULL);
GO

-- ============================================================================
-- Seed 8-Semester Extracurricular Progression (All Departments)
-- ============================================================================
INSERT INTO dbo.SemesterPlans (SemesterNumber, AcademicFoundation, ExtracurricularFocus)
VALUES
    (1, N'Core foundations & university transition', N'Current course fundamentals|Professional documents & spreadsheets|Versioned folders or GitHub|Small 2-week starter project'),
    (2, N'Core discipline concepts & quantitative reasoning', N'Structured problem-solving|Core department tool basics|Clear project documentation|Club or society participation'),
    (3, N'Intermediate theory & analysis', N'Applied lab/studio/case exercises|Data literacy & charts|Mini-project tied to coursework|Peer feedback'),
    (4, N'Core systems, methods & design', N'End-to-end 2-4 week project|Competitions, hackathons, moot court, or design challenges|Portfolio curation'),
    (5, N'Applied engineering, management, media, or law', N'Industry-standard tools (CAD, LTspice, Revit, Power BI, SPSS, or web frameworks)|Team collaboration'),
    (6, N'Specialization tracks & integrated projects', N'Cross-disciplinary projects|Presentations & technical/professional writing|Supervised lab or studio work'),
    (7, N'Major electives & Research Methodology', N'Literature review & research gap|Capstone/thesis preparation|Data analysis & reproducible evidence'),
    (8, N'Internship, thesis, or capstone portfolio', N'Complete portfolio review|CV & interview preparation|Internship or job applications|Final thesis or capstone presentation');
GO

-- ============================================================================
-- Seed Recommended Online Learning Resources (78 Resources Across All 9 Depts)
-- ============================================================================
INSERT INTO dbo.LearningResources (DisplayOrder, Category, PlatformName, Url)
VALUES
    -- CSE (16)
    (1,  N'CSE · C++',                      N'LearnCpp',                   N'https://www.learncpp.com/'),
    (2,  N'CSE · DSA',                      N'NeetCode',                   N'https://neetcode.io/'),
    (3,  N'CSE · Visual DSA',               N'VisuAlgo',                   N'https://visualgo.net/'),
    (4,  N'CSE · Competitive Programming',  N'Codeforces',                 N'https://codeforces.com/'),
    (5,  N'CSE · Coding Interviews',        N'LeetCode',                   N'https://leetcode.com/'),
    (6,  N'CSE · Problem Set',              N'CSES Problem Set',           N'https://cses.fi/problemset/'),
    (7,  N'CSE · Web Docs',                 N'MDN Web Docs',               N'https://developer.mozilla.org/'),
    (8,  N'CSE · Frontend Practice',        N'Frontend Mentor',            N'https://www.frontendmentor.io/'),
    (9,  N'CSE · Full-Stack',               N'freeCodeCamp',               N'https://www.freecodecamp.org/'),
    (10, N'CSE · C# & .NET',                N'Microsoft .NET Docs',        N'https://learn.microsoft.com/en-us/dotnet/'),
    (11, N'CSE · SQL Practice',             N'SQLBolt',                    N'https://sqlbolt.com/'),
    (12, N'CSE · AI & Data Science',        N'Kaggle Learn',               N'https://www.kaggle.com/learn'),
    (13, N'CSE · NLP & Transformers',       N'Hugging Face Learn',         N'https://huggingface.co/learn'),
    (14, N'CSE · Computer Vision',          N'OpenCV Docs',                N'https://docs.opencv.org/'),
    (15, N'CSE · Cybersecurity',            N'TryHackMe',                  N'https://tryhackme.com/'),
    (16, N'CSE · Software Testing',         N'Playwright Docs',            N'https://playwright.dev/'),

    -- EEE (8)
    (17, N'EEE · Circuit Simulator',        N'Falstad Circuit Simulator',  N'https://www.falstad.com/circuit/'),
    (18, N'EEE · SPICE & Analog',           N'Analog Devices LTspice',     N'https://www.analog.com/en/resources/design-tools-and-calculators/ltspice-simulator.html'),
    (19, N'EEE · PCB Design',               N'KiCad EDA',                  N'https://www.kicad.org/'),
    (20, N'EEE · Digital Logic',            N'Logisim Evolution',          N'https://github.com/logisim-evolution/logisim-evolution'),
    (21, N'EEE · Control & Simulink',       N'MATLAB & Simulink Onramp',   N'https://matlabacademy.mathworks.com/'),
    (22, N'EEE · Embedded & IoT',           N'Arduino Docs',               N'https://docs.arduino.cc/'),
    (23, N'EEE · ESP32 Firmware',           N'Espressif ESP-IDF Docs',     N'https://docs.espressif.com/'),
    (24, N'EEE · Electronics Theory',       N'All About Circuits',         N'https://www.allaboutcircuits.com/'),

    -- IPE (7)
    (25, N'IPE · 3D CAD',                   N'FreeCAD Documentation',      N'https://wiki.freecad.org/'),
    (26, N'IPE · CAD & CAM',                N'Autodesk Fusion Learn',      N'https://www.autodesk.com/learn'),
    (27, N'IPE · BI Dashboards',            N'Microsoft Learn Power BI',   N'https://learn.microsoft.com/en-us/power-bi/'),
    (28, N'IPE · Optimization',             N'Google OR-Tools',            N'https://developers.google.com/optimization'),
    (29, N'IPE · Discrete Simulation',      N'SimPy Documentation',        N'https://simpy.readthedocs.io/'),
    (30, N'IPE · Six Sigma & Quality',      N'ASQ Quality Resources',      N'https://asq.org/quality-resources'),
    (31, N'IPE · Operations & SCM',         N'MIT OpenCourseWare',         N'https://ocw.mit.edu/'),

    -- BBA (7)
    (32, N'BBA · Finance & Modeling',       N'Corporate Finance Institute',N'https://corporatefinanceinstitute.com/resources/'),
    (33, N'BBA · Accounting',               N'AccountingCoach',            N'https://www.accountingcoach.com/'),
    (34, N'BBA · Economic Data',            N'World Bank Open Data',       N'https://data.worldbank.org/'),
    (35, N'BBA · Market Research',          N'Google Trends',              N'https://trends.google.com/'),
    (36, N'BBA · Digital Marketing',        N'Google Skillshop',           N'https://skillshop.withgoogle.com/'),
    (37, N'BBA · Business Strategy',        N'Strategyzer Canvas Library', N'https://www.strategyzer.com/library'),
    (38, N'BBA · Analytics & BI',           N'Microsoft Power BI Training',N'https://learn.microsoft.com/en-us/training/powerplatform/power-bi'),

    -- MMC (7)
    (39, N'MMC · Video Editing',            N'DaVinci Resolve Training',   N'https://www.blackmagicdesign.com/products/davinciresolve/training'),
    (40, N'MMC · Audio & Podcasting',       N'Audacity Guides',            N'https://support.audacityteam.org/'),
    (41, N'MMC · Data Journalism',          N'Datawrapper Academy',        N'https://academy.datawrapper.de/'),
    (42, N'MMC · Visual Storytelling',      N'Flourish Studio',            N'https://flourish.studio/'),
    (43, N'MMC · Reporting & Ethics',       N'Poynter Journalism',         N'https://www.poynter.org/'),
    (44, N'MMC · Photo Editing',            N'Darktable User Manual',      N'https://docs.darktable.org/'),
    (45, N'MMC · Digital Publishing',       N'WordPress Learn',            N'https://learn.wordpress.org/'),

    -- English (7)
    (46, N'English · Academic Writing',     N'Purdue OWL',                 N'https://owl.purdue.edu/'),
    (47, N'English · Corpus Linguistics',   N'AntConc Corpus Toolkit',     N'https://www.laurenceanthony.net/software/antconc/'),
    (48, N'English · Phonetics',            N'Praat Official',             N'https://www.fon.hum.uva.nl/praat/'),
    (49, N'English · Classic Literature',   N'Project Gutenberg',          N'https://www.gutenberg.org/'),
    (50, N'English · Language Teaching',    N'TeachingEnglish',            N'https://www.teachingenglish.org.uk/'),
    (51, N'English · Usage & Grammar',      N'Cambridge Dictionary',       N'https://dictionary.cambridge.org/'),
    (52, N'English · Open Literature',      N'Standard Ebooks',            N'https://standardebooks.org/'),

    -- Architecture (7)
    (53, N'Architecture · GIS & Urban',     N'QGIS Documentation',         N'https://docs.qgis.org/'),
    (54, N'Architecture · Climate & Solar', N'Ladybug Tools',              N'https://www.ladybug.tools/'),
    (55, N'Architecture · 3D & Rendering',  N'Blender Documentation',      N'https://docs.blender.org/'),
    (56, N'Architecture · Vector & Boards', N'Inkscape Learn',             N'https://inkscape.org/learn/'),
    (57, N'Architecture · Case Studies',    N'ArchDaily',                  N'https://www.archdaily.com/'),
    (58, N'Architecture · CAD & BIM',       N'Autodesk Learning',          N'https://www.autodesk.com/learn'),
    (59, N'Architecture · Sustainable Design',N'2030 Palette',             N'https://www.2030palette.org/'),

    -- LLB (7)
    (60, N'LLB · National Statutes',        N'Official Laws Portal',       N'http://bdlaws.minlaw.gov.bd/'),
    (61, N'LLB · Supreme Court',            N'Supreme Court Portal',       N'https://www.supremecourt.gov.bd/'),
    (62, N'LLB · Case Law Search',          N'Google Scholar Case Law',    N'https://scholar.google.com/'),
    (63, N'LLB · Legal Reference',          N'Cornell LII',                N'https://www.law.cornell.edu/'),
    (64, N'LLB · International Law',        N'UN Treaty Collection',       N'https://treaties.un.org/'),
    (65, N'LLB · Human Rights',             N'OHCHR Resources',            N'https://www.ohchr.org/'),
    (66, N'LLB · Legal Journals',           N'DOAJ Open Law Journals',     N'https://doaj.org/'),

    -- Pharmacy (7)
    (67, N'Pharmacy · Biomedical Papers',   N'PubMed (NCBI)',              N'https://pubmed.ncbi.nlm.nih.gov/'),
    (68, N'Pharmacy · Drug Chemistry',      N'PubChem (NCBI)',             N'https://pubchem.ncbi.nlm.nih.gov/'),
    (69, N'Pharmacy · Clinical Trials',     N'ClinicalTrials.gov',         N'https://clinicaltrials.gov/'),
    (70, N'Pharmacy · Quality & GMP',       N'WHO GMP Standards',          N'https://www.who.int/teams/health-product-policy-and-standards/standards-and-specifications/norms-and-standards/gmp'),
    (71, N'Pharmacy · ICH Guidelines',      N'ICH Guidelines',             N'https://www.ich.org/page/ich-guidelines'),
    (72, N'Pharmacy · Drug Reference',      N'DrugBank Online',            N'https://go.drugbank.com/'),
    (73, N'Pharmacy · Biostatistics',       N'R for Data Science',         N'https://r4ds.hadley.nz/'),

    -- Shared (5)
    (74, N'Shared · Academic Search',       N'Google Scholar',             N'https://scholar.google.com/'),
    (75, N'Shared · Literature Discovery',  N'Semantic Scholar',           N'https://www.semanticscholar.org/'),
    (76, N'Shared · Citations',             N'Zotero',                     N'https://www.zotero.org/'),
    (77, N'Shared · Academic Writing',      N'Overleaf Learn',             N'https://www.overleaf.com/learn'),
    (78, N'Shared · Version Control',       N'GitHub Skills',              N'https://skills.github.com/');
GO

-- ============================================================================
-- Seed Graduation Readiness Checklist (All 9 Departments)
-- ============================================================================
DECLARE @ChecklistStudentId INT = (SELECT Id FROM dbo.Students WHERE Email = N'amartay@acadex.edu');

INSERT INTO dbo.ChecklistItems (StudentId, DepartmentCode, Category, Title, IsCompleted, DisplayOrder)
VALUES
    -- 1. CSE
    (@ChecklistStudentId, N'CSE', N'Programming & Problem-Solving', N'Strong knowledge of one primary programming language (C++/C#/Python)', 1, 1),
    (@ChecklistStudentId, N'CSE', N'Programming & Problem-Solving', N'150-250 quality DSA problems solved', 0, 2),
    (@ChecklistStudentId, N'CSE', N'Programming & Problem-Solving', N'Participated in coding contests', 1, 3),
    (@ChecklistStudentId, N'CSE', N'Programming & Problem-Solving', N'Good understanding of OOP and algorithms', 1, 4),
    (@ChecklistStudentId, N'CSE', N'Software Development', N'3-4 complete documented projects on GitHub', 0, 5),
    (@ChecklistStudentId, N'CSE', N'Software Development', N'Database design, normalization, and advanced SQL', 1, 6),
    (@ChecklistStudentId, N'CSE', N'Software Development', N'REST API development and authentication', 0, 7),
    (@ChecklistStudentId, N'CSE', N'Software Development', N'Git, deployment, unit/integration testing, and Docker basics', 0, 8),
    (@ChecklistStudentId, N'CSE', N'AI & Data Skills', N'Python, NumPy, and Pandas workflows', 1, 9),
    (@ChecklistStudentId, N'CSE', N'AI & Data Skills', N'At least 2 practical ML or data science projects', 0, 10),
    (@ChecklistStudentId, N'CSE', N'AI & Data Skills', N'One specialization project in NLP or Computer Vision', 0, 11),
    (@ChecklistStudentId, N'CSE', N'Professional Development', N'Professional CV, LinkedIn, internship, or research paper', 1, 12),

    -- 2. EEE
    (@ChecklistStudentId, N'EEE', N'Circuits & Electronics', N'DC/AC analysis, Kirchhoff''s laws, and supervised multimeter/oscilloscope practice', 1, 1),
    (@ChecklistStudentId, N'EEE', N'Circuits & Electronics', N'Designed and simulated circuits in LTspice, Multisim, or Proteus', 1, 2),
    (@ChecklistStudentId, N'EEE', N'Circuits & Electronics', N'Designed a small PCB layout in KiCad or EasyEDA', 0, 3),
    (@ChecklistStudentId, N'EEE', N'Digital Logic & Embedded', N'Implemented combinational/sequential logic or HDL in Logisim/Vivado', 1, 4),
    (@ChecklistStudentId, N'EEE', N'Digital Logic & Embedded', N'Built microcontroller projects using Arduino/ESP32 and sensors', 0, 5),
    (@ChecklistStudentId, N'EEE', N'Digital Logic & Embedded', N'Practiced interrupts, ADC, PWM, and serial communication in embedded C/C++', 0, 6),
    (@ChecklistStudentId, N'EEE', N'Power, Machines & Control', N'Analyzed transformers/motors and PID control in MATLAB/Simulink', 0, 7),
    (@ChecklistStudentId, N'EEE', N'Power, Machines & Control', N'Completed power-factor, load-flow, or renewable solar sizing study', 0, 8),
    (@ChecklistStudentId, N'EEE', N'Safety & Portfolio', N'Strictly followed lab safety & qualified supervision on all high-voltage work', 1, 9),
    (@ChecklistStudentId, N'EEE', N'Safety & Portfolio', N'Compiled simulations, PCB files, firmware code, and lab reports into a portfolio', 0, 10),

    -- 3. IPE
    (@ChecklistStudentId, N'IPE', N'CAD & Manufacturing', N'Created 2D/3D engineering drawings and assemblies in AutoCAD or SolidWorks', 1, 1),
    (@ChecklistStudentId, N'IPE', N'CAD & Manufacturing', N'Prepared a process plan and machining-cost/time comparison', 0, 2),
    (@ChecklistStudentId, N'IPE', N'CAD & Manufacturing', N'Completed material comparison and basic stress/redesign study', 0, 3),
    (@ChecklistStudentId, N'IPE', N'Operations & Planning', N'Built an LP/routing/inventory optimization model in Excel Solver or Python PuLP', 1, 4),
    (@ChecklistStudentId, N'IPE', N'Operations & Planning', N'Built a production schedule, MRP, or assembly-line balancing study', 0, 5),
    (@ChecklistStudentId, N'IPE', N'Quality & Supply Chain', N'Analyzed defects with control charts, Pareto, FMEA, or DMAIC case study', 0, 6),
    (@ChecklistStudentId, N'IPE', N'Quality & Supply Chain', N'Built a supplier scorecard, warehouse layout, or demand dashboard in Power BI', 0, 7),
    (@ChecklistStudentId, N'IPE', N'Industry 4.0 & Portfolio', N'Built a discrete-event queue simulation (SimPy/Arena) or downtime dashboard', 0, 8),
    (@ChecklistStudentId, N'IPE', N'Industry 4.0 & Portfolio', N'Documented ergonomics/work-study report and industrial visit learnings', 1, 9),

    -- 4. BBA
    (@ChecklistStudentId, N'BBA', N'Accounting & Finance', N'Prepared sample income statement, balance sheet, and cash flow statements', 1, 1),
    (@ChecklistStudentId, N'BBA', N'Accounting & Finance', N'Built a break-even calculator and product-costing workbook in Excel', 1, 2),
    (@ChecklistStudentId, N'BBA', N'Accounting & Finance', N'Evaluated a project using NPV, IRR, and financial ratios', 0, 3),
    (@ChecklistStudentId, N'BBA', N'Marketing & Strategy', N'Created a marketing plan, customer persona, and competitor analysis', 1, 4),
    (@ChecklistStudentId, N'BBA', N'Marketing & Strategy', N'Drafted a Business Model Canvas, SWOT/PESTLE, and pitch deck', 0, 5),
    (@ChecklistStudentId, N'BBA', N'Analytics & Economics', N'Analyzed survey/sales data using Excel, SPSS, or Power BI KPI dashboards', 0, 6),
    (@ChecklistStudentId, N'BBA', N'Analytics & Economics', N'Prepared an industry/inflation trend report using World Bank/official data', 0, 7),
    (@ChecklistStudentId, N'BBA', N'Career & Management', N'Completed HR recruitment plan, supply-chain map, or case-competition presentation', 0, 8),
    (@ChecklistStudentId, N'BBA', N'Career & Management', N'Updated CV, LinkedIn, and internship/company case portfolio', 1, 9),

    -- 5. MMC
    (@ChecklistStudentId, N'MMC', N'Writing & Ethics', N'Written campus news reports, interviews, and fact-checked features', 1, 1),
    (@ChecklistStudentId, N'MMC', N'Writing & Ethics', N'Analyzed a media ethics/privacy case and built a brand-copy portfolio', 1, 2),
    (@ChecklistStudentId, N'MMC', N'Photo, Video & Audio', N'Produced a photo essay using Lightroom, Darktable, or GIMP', 0, 3),
    (@ChecklistStudentId, N'MMC', N'Photo, Video & Audio', N'Shot and edited a short documentary or news package in DaVinci/Premiere', 0, 4),
    (@ChecklistStudentId, N'MMC', N'Photo, Video & Audio', N'Recorded and edited a podcast episode or radio feature in Audacity', 0, 5),
    (@ChecklistStudentId, N'MMC', N'PR, Digital & Data', N'Designed a PR campaign, press kit, or crisis-response plan', 0, 6),
    (@ChecklistStudentId, N'MMC', N'PR, Digital & Data', N'Published a digital news page, newsletter, or Datawrapper/Flourish data story', 0, 7),
    (@ChecklistStudentId, N'MMC', N'Portfolio & Showreel', N'Compiled published articles, showreel, and campaign plans into a media portfolio', 0, 8),

    -- 6. ENG
    (@ChecklistStudentId, N'ENG', N'Academic Writing & Linguistics', N'Compiled an essay, proposal, and revised-draft portfolio with Zotero citations', 1, 1),
    (@ChecklistStudentId, N'ENG', N'Academic Writing & Linguistics', N'Completed a corpus-based word study or language analysis using AntConc/Praat', 0, 2),
    (@ChecklistStudentId, N'ENG', N'Literature & Criticism', N'Written comparative literary analyses applying two critical theory lenses', 1, 3),
    (@ChecklistStudentId, N'ENG', N'Speaking & Translation', N'Built a debate/recorded-speech portfolio and peer-reviewed presentations', 0, 4),
    (@ChecklistStudentId, N'ENG', N'Speaking & Translation', N'Completed a Bangla-English translation portfolio with commentary', 0, 5),
    (@ChecklistStudentId, N'ENG', N'Teaching, Research & Editing', N'Designed a mini English lesson plan, rubric, and vocabulary resource', 0, 6),
    (@ChecklistStudentId, N'ENG', N'Teaching, Research & Editing', N'Conducted a research study on writing, media language, or bilingualism', 0, 7),
    (@ChecklistStudentId, N'ENG', N'Teaching, Research & Editing', N'Published editorial/copyediting samples in a blog, newsletter, or literary zine', 0, 8),

    -- 7. ARCH
    (@ChecklistStudentId, N'ARCH', N'Design & Graphics', N'Completed concept-to-presentation studio projects (residence/community space)', 1, 1),
    (@ChecklistStudentId, N'ARCH', N'Design & Graphics', N'Produced a full drawing set (plans, sections, elevations) in AutoCAD/hand drawing', 1, 2),
    (@ChecklistStudentId, N'ARCH', N'Materials & Structures', N'Prepared material comparison boards and wall-section detailing', 0, 3),
    (@ChecklistStudentId, N'ARCH', N'Materials & Structures', N'Created structural grid concepts (reviewed with qualified instructors)', 0, 4),
    (@ChecklistStudentId, N'ARCH', N'Climate & Urban Design', N'Performed sun-path, shading, and daylight analysis using Climate Consultant/Ladybug', 0, 5),
    (@ChecklistStudentId, N'ARCH', N'Climate & Urban Design', N'Completed a neighborhood mapping or public-space redesign using QGIS', 0, 6),
    (@ChecklistStudentId, N'ARCH', N'BIM & Portfolio', N'Built a coordinated BIM model and rendered walkthrough (Revit/SketchUp/Blender)', 0, 7),
    (@ChecklistStudentId, N'ARCH', N'BIM & Portfolio', N'Curated sketches, drawings, models, and renders into an edited design portfolio', 0, 8),

    -- 8. LLB
    (@ChecklistStudentId, N'LLB', N'Legal Research & Core Law', N'Drafted verified case briefs, statute analyses, and legal research memos', 1, 1),
    (@ChecklistStudentId, N'LLB', N'Legal Research & Core Law', N'Built a constitutional & administrative law case-note portfolio', 0, 2),
    (@ChecklistStudentId, N'LLB', N'Contracts, Property & Corporate', N'Analyzed contract clauses and prepared a plain-language contract checklist', 1, 3),
    (@ChecklistStudentId, N'LLB', N'Contracts, Property & Corporate', N'Completed a hypothetical property transaction & company-law compliance checklist', 0, 4),
    (@ChecklistStudentId, N'LLB', N'Procedure & Advocacy', N'Prepared a criminal procedure flowchart and evidence issue-spotting case file', 0, 5),
    (@ChecklistStudentId, N'LLB', N'Procedure & Advocacy', N'Participated in moot court, mock trial, or client-interviewing simulation', 0, 6),
    (@ChecklistStudentId, N'LLB', N'Human Rights & Drafting', N'Drafted a moot memorial, legal opinion, or public legal-awareness brief', 0, 7),
    (@ChecklistStudentId, N'LLB', N'Ethics & Portfolio', N'Verified all work against current official laws under qualified supervision', 1, 8),

    -- 9. PHARM
    (@ChecklistStudentId, N'PHARM', N'Pharmaceutics & Chemistry', N'Completed literature-based dosage-form and drug-structure (PubChem) comparisons', 1, 1),
    (@ChecklistStudentId, N'PHARM', N'Pharmaceutics & Chemistry', N'Prepared an evidence-based pharmacology drug-class & mechanism infographic', 0, 2),
    (@ChecklistStudentId, N'PHARM', N'Analysis & PK', N'Simulated educational PK curves and calibration-curve/HPLC method comparisons', 0, 3),
    (@ChecklistStudentId, N'PHARM', N'Analysis & PK', N'Followed approved biosafety protocols for all supervised microbiology lab work', 1, 4),
    (@ChecklistStudentId, N'PHARM', N'Clinical & QA/GMP', N'Completed a simulated medication-review case and patient-safety leaflet', 0, 5),
    (@ChecklistStudentId, N'PHARM', N'Clinical & QA/GMP', N'Drafted a mock SOP, deviation report, or stability-data dashboard (GMP/GLP)', 0, 6),
    (@ChecklistStudentId, N'PHARM', N'Research & Regulations', N'Conducted a literature review or anonymized-dataset analysis using PubMed/SPSS/R', 0, 7),
    (@ChecklistStudentId, N'PHARM', N'Research & Regulations', N'Adhered strictly to national Pharmacy Council & institutional lab regulations', 1, 8);
GO

-- ============================================================================
-- 11 & 12. Multi-Department Roadmap Tables (Departments + DepartmentTracks)
-- ============================================================================
CREATE TABLE dbo.Departments (
    Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Code              NVARCHAR(20)      NOT NULL,
    Name              NVARCHAR(120)     NOT NULL,
    Slug              NVARCHAR(80)      NOT NULL UNIQUE,
    Category          NVARCHAR(80)      NOT NULL,
    Summary           NVARCHAR(400)     NOT NULL,
    CareerDirections  NVARCHAR(MAX)     NOT NULL,
    PortfolioEvidence NVARCHAR(MAX)     NOT NULL,
    SafetyNote        NVARCHAR(500)     NULL,
    DisplayOrder      INT               NOT NULL
);
GO

CREATE TABLE dbo.DepartmentTracks (
    Id                INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    DepartmentId      INT               NOT NULL,
    TrackCode         NVARCHAR(8)       NOT NULL,
    Title             NVARCHAR(160)     NOT NULL,
    LearnTopics       NVARCHAR(MAX)     NOT NULL,
    ToolsAndPlatforms NVARCHAR(MAX)     NOT NULL,
    Projects          NVARCHAR(MAX)     NOT NULL,
    TrackNote         NVARCHAR(400)     NULL,
    DisplayOrder      INT               NOT NULL,
    CONSTRAINT FK_DepartmentTracks_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(Id) ON DELETE CASCADE
);
GO

INSERT INTO dbo.Departments (Code, Name, Slug, Category, Summary, CareerDirections, PortfolioEvidence, SafetyNote, DisplayOrder)
VALUES
(N'CSE', N'Computer Science and Engineering', N'cse', N'Engineering & Computing',
 N'Programming, DSA, web & .NET engineering, AI/ML/NLP/CVPR, systems, security, testing, and research.',
 N'Software Engineering, Full-Stack Development, AI/ML Engineering, Data Science, Cybersecurity, Research',
 N'3-4 documented projects|GitHub profile|Deployed application|SQL & API skills|DSA practice|One AI/ML or software specialization',
 NULL, 1),

(N'EEE', N'Electrical and Electronic Engineering', N'eee', N'Engineering & Computing',
 N'Circuits, electronics, digital logic & HDL, machines, power systems, control, signals, embedded systems, and renewables.',
 N'Power and Energy, Electronics, Embedded Systems, Telecommunications, Automation, Control, Renewable Energy, Research',
 N'Circuit simulations|PCB files|Microcontroller code|Lab reports|Measured results|Project demonstrations',
 N'Safety: Never experiment with mains or high-voltage circuits without qualified supervision and proper lab safety procedures.', 2),

(N'IPE', N'Industrial and Production Engineering', N'ipe', N'Engineering & Computing',
 N'CAD modeling, mechanics, manufacturing, operations research, production planning, Six Sigma, supply chain, ergonomics, and Industry 4.0.',
 N'Production, Quality, Supply Chain, Operations, Planning, Process Improvement, Industrial Analytics, Manufacturing Systems',
 N'Process-improvement case|Optimization model|Power BI dashboard|CAD design|Simulation study',
 NULL, 3),

(N'BBA', N'Business Administration', N'bba', N'Business & Management',
 N'Management, accounting, corporate finance, marketing, HR, analytics, economics, entrepreneurship, and supply chain.',
 N'Finance, Accounting, Marketing, HR, Business Analytics, Operations, Entrepreneurship, Banking, Management',
 N'Excel financial model|Power BI dashboard|Market research report|Business plan|Case-study presentation',
 NULL, 4),

(N'MMC', N'Media and Mass Communication', N'mmc', N'Media & Humanities',
 N'News reporting, media ethics, copywriting, photojournalism, film, audio/podcasting, PR, digital journalism, and data storytelling.',
 N'Journalism, Broadcasting, Video Production, PR, Advertising, Digital Content, Communication Strategy, Media Research',
 N'Published articles|Photo essays|Edited videos|Podcasts|Campaign plans|Showreel',
 NULL, 5),

(N'ENG', N'English', N'english', N'Media & Humanities',
 N'Academic writing, linguistics, literature, critical theory, public speaking, translation, ELT, corpus research, and publishing.',
 N'Teaching, Editing, Publishing, Translation, Communications, Content Writing, Research, Media, Further Study',
 N'Writing & editing samples|Translations|Presentations|Lesson plans|Research paper',
 NULL, 6),

(N'ARCH', N'Architecture', N'architecture', N'Design & Built Environment',
 N'Design studio, graphics, building materials, structures, climate-responsive design, services, history, urban design, BIM, and practice.',
 N'Architectural Design, BIM, Visualization, Interior Design, Urban Design, Landscape, Conservation, Research',
 N'Process sketches|Plans, sections & elevations|Models|Renderings|Diagrams|Curated design portfolio',
 N'Safety: Real structural design and life-safety decisions must always be checked by qualified professionals.', 7),

(N'LLB', N'Law (LLB)', N'llb', N'Law & Healthcare',
 N'Legal method, constitutional, contract, criminal, evidence, property, corporate, labour/human rights, international law, and moot court.',
 N'Legal Practice, Judiciary Preparation, Corporate Legal Work, Compliance, Human Rights, Policy, Research, Academia',
 N'Research memos|Case briefs|Moot court work|Drafting samples|Verified legal writing',
 N'Important: Laws and procedures change. Use current official legal sources and qualified supervision. Student exercises are not legal advice.', 8),

(N'PHARM', N'Pharmacy', N'pharmacy', N'Law & Healthcare',
 N'Pharmaceutics, medicinal chemistry, pharmacology, pharmacognosy, PK, analysis, microbiology, clinical & hospital pharmacy, QA/GMP, and biostatistics.',
 N'Pharmaceutical Industry, QA, QC, Regulatory Affairs, Production, Research, Hospital/Community Pharmacy, Clinical Research, Academia',
 N'Literature reviews|Data analysis|SOP exercises|Quality reports|Research posters|Supervised lab experience',
 N'Important: Follow national Pharmacy Council, institutional, and biosafety regulations. Never provide unsupervised medical advice or handle medicines/biological materials outside authorized settings.', 9);
GO

-- Seed Department Tracks (each batch resolves DepartmentId locally)
DECLARE @DeptCSE INT = (SELECT Id FROM dbo.Departments WHERE Code = N'CSE');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptCSE, N'A', N'Programming Fundamentals and C++', N'Problem solving, debugging, clean code, functions, pointers, memory, OOP, C++ STL, Git, GitHub, CLI, documentation', N'LearnCpp|HackerRank|Codeforces|CSES|LeetCode', N'Student/Banking/Library/Inventory management system|Quiz app|File-based record manager', NULL, 1),
(@DeptCSE, N'B', N'Data Structures and Algorithms', N'Arrays, linked lists, stacks, queues, trees, heaps, hash tables, graphs, tries, sorting, searching, greedy, backtracking, DP, BFS, DFS, two pointers, sliding window, binary search, recursion', N'VisuAlgo|LeetCode|GeeksforGeeks|NeetCode|CSES|Codeforces', N'Data-structure visualizer|Pathfinding visualizer|Contact manager', NULL, 2),
(@DeptCSE, N'C', N'Web Technology and Advanced Web Technology', N'HTML, CSS, JavaScript, responsive design, accessibility, DOM, ES6+, React, TypeScript, HTTP, REST APIs, JSON, authentication, JWT, deployment', N'MDN|freeCodeCamp|Frontend Mentor|Postman|GitHub', N'Personal portfolio|Student portal|E-commerce frontend|Job portal|API dashboard', NULL, 3),
(@DeptCSE, N'D', N'C#, Database, and ASP.NET Core', N'C#, OOP, SOLID, collections, LINQ, async/await, DI, SQL, ER diagrams, normalization, joins, transactions, indexes, ASP.NET Core MVC, Razor, EF Core, Identity, role-based authorization, REST APIs', N'Visual Studio|SQL Server|MySQL|PostgreSQL|Postman|xUnit/NUnit', N'Bookstore|Hospital management|Inventory|E-commerce|University portal|Course recommendation system', NULL, 4),
(@DeptCSE, N'E', N'AI, Machine Learning, NLP, Data Science, Data Mining, and CVPR', N'Search algorithms, regression, classification, trees, SVM, clustering, model evaluation, EDA, tokenization, TF-IDF, embeddings, transformers, association rules, Apriori, CNNs, object detection, segmentation', N'Python|NumPy|Pandas|Matplotlib|Scikit-learn|XGBoost|Jupyter|Colab|Kaggle|NLTK|spaCy|Hugging Face|OpenCV|PyTorch|TensorFlow', N'Student performance/flood risk/house price prediction|Bengali fake-news or sentiment analysis|Chatbot|Speech transcription|Product recommendation|Traffic-sign detection|Flood-damage image classification', NULL, 5),
(@DeptCSE, N'F', N'TOC, Compiler Design, Network Security, SQT, and Research Methodology', N'DFA/NFA, regex, CFG, PDA, Turing machines, lexical/syntax/semantic analysis, AST, parsing, code generation, networking, encryption, defensive testing, SQT automation, literature review, research gap, citations', N'JFLAP|Flex/Bison|ANTLR|Wireshark|Playwright|Postman|Google Scholar|Zotero', N'Automata simulator|Mini compiler|Secure login system|Automated software tests|Reproducible research project', NULL, 6);

DECLARE @DeptEEE INT = (SELECT Id FROM dbo.Departments WHERE Code = N'EEE');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptEEE, N'A', N'Circuit Analysis and Electrical Circuits', N'DC/AC circuit analysis, Kirchhoff''s laws, Thevenin/Norton equivalents, transient response, phasors, reading circuit diagrams, multimeters and oscilloscopes under supervision', N'LTspice|Multisim|Proteus|Falstad Circuit Simulator', N'Adjustable DC power supply|Battery-level indicator|Audio amplifier|Sensor alarm', NULL, 1),
(@DeptEEE, N'B', N'Electronics and Semiconductor Devices', N'Diodes, rectifiers, transistors, MOSFETs, op-amps, filters, voltage regulators, datasheets, soldering, PCB fundamentals', N'Proteus|LTspice|KiCad|EasyEDA', N'Automatic night lamp|Temperature-controlled fan|Regulated power supply|Small PCB', NULL, 2),
(@DeptEEE, N'C', N'Digital Logic Design and HDL', N'Boolean algebra, logic gates, combinational/sequential circuits, flip-flops, counters, registers, finite-state machines, introductory Verilog/VHDL', N'Logisim Evolution|Digital|Vivado or Quartus', N'Digital clock|Traffic-light controller|Simple ALU|Electronic voting prototype', NULL, 3),
(@DeptEEE, N'D', N'Electrical Machines', N'Transformers, DC machines, induction motors, synchronous machines, motor characteristics, efficiency', N'MATLAB/Simulink|Supervised electrical-machine labs', N'Motor-performance analysis|Transformer efficiency study|Motor speed-control simulation', NULL, 4),
(@DeptEEE, N'E', N'Power Systems', N'Generation, transmission, distribution, load flow, power factor, fault analysis, protection, renewable integration', N'MATLAB/Simulink|ETAP|DIgSILENT PowerFactory|Excel', N'Solar rooftop feasibility calculator|Load forecasting|Power-factor correction study|Distribution-loss analysis', NULL, 5),
(@DeptEEE, N'F', N'Control Systems', N'Transfer functions, block diagrams, stability, PID controllers, time response, frequency response', N'MATLAB/Simulink|Python Control Systems Library', N'DC motor speed control|Inverted-pendulum simulation|Temperature control|Water-tank level control', NULL, 6),
(@DeptEEE, N'G', N'Signals, Systems, and Communication Engineering', N'Fourier/Laplace transforms, sampling, filtering, modulation, antennas, communication channels', N'MATLAB|GNU Radio|Python SciPy', N'Audio filter|AM/FM modulation simulation|Noise removal|Introductory SDR experiment', NULL, 7),
(@DeptEEE, N'H', N'Microprocessors, Microcontrollers, and Embedded Systems', N'Embedded C/C++, interrupts, timers, ADC, PWM, serial communication, Arduino, ESP32, sensor interfacing', N'Arduino IDE|PlatformIO|Tinkercad Circuits|Proteus|KiCad', N'Smart irrigation|Energy meter|Home automation|Obstacle-avoiding robot|IoT monitor', NULL, 8),
(@DeptEEE, N'I', N'Renewable Energy and Power Electronics', N'Solar PV, wind energy, batteries, inverters, converters, PWM, energy storage', N'PVsyst|MATLAB/Simulink|LTspice|Excel', N'Solar sizing tool|MPPT simulation|Battery monitor|Inverter simulation', NULL, 9);

DECLARE @DeptIPE INT = (SELECT Id FROM dbo.Departments WHERE Code = N'IPE');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptIPE, N'A', N'Engineering Drawing and CAD', N'Technical drawing, dimensioning, tolerances, assembly drawings, 2D/3D modeling', N'AutoCAD|SolidWorks|Fusion 360|FreeCAD', N'Model a mechanical part|Prepare an assembly drawing|Design a simple product', NULL, 1),
(@DeptIPE, N'B', N'Engineering Mechanics and Materials', N'Statics, dynamics, stress/strain, material properties, failure, heat treatment, material selection', N'Excel|MATLAB|ANSYS', N'Material comparison|Basic stress analysis|Product redesign for lower weight/cost', NULL, 2),
(@DeptIPE, N'C', N'Manufacturing Processes', N'Casting, machining, welding, forming, additive manufacturing, CNC, process planning, tolerances, surface finish', N'CAD/CAM software|CNC simulation|Excel', N'Process plan|Machining-time calculation|Manufacturing-cost comparison', NULL, 3),
(@DeptIPE, N'D', N'Operations Research and Optimization', N'Linear programming, transportation, assignment, inventory models, queuing theory, simulation', N'Excel Solver|Python PuLP|OR-Tools|MATLAB', N'Production optimizer|Delivery-route model|Workforce scheduling|Inventory optimization', NULL, 4),
(@DeptIPE, N'E', N'Production Planning and Control', N'Forecasting, capacity planning, MRP, scheduling, line balancing, bottleneck analysis, shop-floor control', N'Excel|ERP demonstrations|Python|MS Project', N'Production schedule|Demand forecast|Assembly-line balancing', NULL, 5),
(@DeptIPE, N'F', N'Quality Control and Six Sigma', N'Statistics, control charts, process capability, Pareto, fishbone, FMEA, root-cause analysis, DMAIC, continuous improvement', N'Minitab|Excel|Python|Power BI', N'Defect analysis|Control-chart dashboard|Small DMAIC case study', NULL, 6),
(@DeptIPE, N'G', N'Supply Chain and Logistics', N'Procurement, warehousing, transportation, demand planning, supplier evaluation, distribution', N'Excel|Power BI|Python|SQL|ERP/SAP learning resources', N'Warehouse layout|Supplier scorecard|Delivery-cost analysis|Demand-planning dashboard', NULL, 7),
(@DeptIPE, N'H', N'Ergonomics, Work Study, and Facilities Planning', N'Time/motion study, work measurement, workplace safety, human factors, facility layout', N'AutoCAD|Excel|Observation with permission', N'Workplace improvement report|Workstation redesign|Facility-layout comparison', NULL, 8),
(@DeptIPE, N'I', N'Simulation, Data Analytics, and Industry 4.0', N'Discrete-event simulation, sensors, IoT, predictive maintenance, digital twins, manufacturing analytics', N'Arena/AnyLogic|SimPy|Python|Power BI|SQL', N'Factory queue simulation|Downtime dashboard|Predictive maintenance prototype|Energy-use analysis', NULL, 9);

DECLARE @DeptBBA INT = (SELECT Id FROM dbo.Departments WHERE Code = N'BBA');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptBBA, N'A', N'Management and Organizational Behavior', N'Planning, organizing, leadership, motivation, team dynamics, organizational culture, decision-making', N'Case studies|Collaboration tools', N'Local company case study|Leadership reflection|Organizational analysis', NULL, 1),
(@DeptBBA, N'B', N'Financial Accounting', N'Journal entries, ledger, trial balance, income statement, balance sheet, cash flow, financial ratios', N'Excel|Google Sheets|Accounting software demos', N'Sample business financial statements|Public-company annual-report analysis', NULL, 2),
(@DeptBBA, N'C', N'Managerial and Cost Accounting', N'Fixed/variable costs, break-even analysis, budgeting, variance analysis, costing, contribution margin', N'Excel|Power BI', N'Product-costing workbook|Break-even calculator|Budget dashboard', NULL, 3),
(@DeptBBA, N'D', N'Finance and Corporate Finance', N'Time value of money, NPV, IRR, capital budgeting, working capital, risk/return, financial planning', N'Excel|Financial calculators|Basic Python', N'Educational project evaluation|Business budget model|Financial-ratio analysis', NULL, 4),
(@DeptBBA, N'E', N'Marketing Management and Consumer Behavior', N'Segmentation, targeting, positioning, branding, customer journey, pricing, marketing research, SEO, social media, email campaigns, content strategy', N'Google Trends|Canva|Platform analytics', N'Local-product marketing plan|Customer persona|Competitor analysis|Campaign report', NULL, 5),
(@DeptBBA, N'F', N'Human Resource Management', N'Recruitment, selection, onboarding, training, performance management, compensation, employee engagement', N'Excel|Survey tools', N'Recruitment plan|Job description|Employee survey|Training-needs analysis', NULL, 6),
(@DeptBBA, N'G', N'Business Statistics and Business Analytics', N'Descriptive statistics, probability, sampling, hypothesis testing, correlation, regression, forecasting', N'Excel|SPSS|Python|Power BI', N'Customer survey analysis|Sales forecast|KPI dashboard', NULL, 7),
(@DeptBBA, N'H', N'Economics and Business Environment', N'Micro/macro economics, inflation, interest rates, exchange rates, market structures, national business environment', N'Excel|World Bank Data|Bureau of Statistics publications', N'Industry analysis|Inflation trend report|Sector comparison', NULL, 8),
(@DeptBBA, N'I', N'Entrepreneurship, Business Communication, and Strategy', N'Business models, value proposition, market validation, business plans, pitching, SWOT, PESTLE, competitive strategy', N'Business Model Canvas|Canva|Excel', N'Validate a business idea|Prepare a business plan|Pitch to a mock panel', NULL, 9),
(@DeptBBA, N'J', N'Operations, Supply Chain, and International Business', N'Process design, inventory, procurement, logistics, quality, trade documentation, global market entry', N'Excel|Power BI', N'Supply-chain map|Inventory policy|Import/export case study|Operations improvement proposal', NULL, 10);

DECLARE @DeptMMC INT = (SELECT Id FROM dbo.Departments WHERE Code = N'MMC');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptMMC, N'A', N'News Writing and Reporting', N'News values, 5Ws and 1H, leads, story structure, interviewing, fact-checking, source verification', N'Google Docs|Fact-checking references', N'Campus news report|Community feature|Interview-based article', NULL, 1),
(@DeptMMC, N'B', N'Media Ethics, Law, and Communication Theory', N'Accuracy, fairness, privacy, consent, representation, media accountability, communication models, framing, agenda-setting', N'Style guides|Case archives', N'Ethical case analysis|Media-literacy guide', NULL, 2),
(@DeptMMC, N'C', N'Feature Writing, Editing, and Copywriting', N'Feature stories, profiles, opinion pieces, headlines, editing, proofreading, brand copy', N'Google Docs|Style guides', N'Long-form feature|Editorial package|Brand-copy portfolio', NULL, 3),
(@DeptMMC, N'D', N'Photography and Photojournalism', N'Exposure, composition, lighting, lenses, visual storytelling, captions, photo ethics', N'Camera/smartphone|Lightroom|Darktable|GIMP', N'Photo essay|Campus event coverage|Documentary photo series', NULL, 4),
(@DeptMMC, N'E', N'Video Production and Film', N'Storyboarding, scripting, shot types, camera operation, lighting, sound, continuity, editing', N'DaVinci Resolve|Premiere Pro|CapCut|Audacity', N'Short documentary|Interview video|Public-service announcement|News package', NULL, 5),
(@DeptMMC, N'F', N'Audio Production, Radio, and Podcasting', N'Voice delivery, scripting, microphone technique, recording, sound editing, publishing', N'Audacity|Reaper|Podcast platforms', N'Podcast episode|Radio bulletin|Audio feature', NULL, 6),
(@DeptMMC, N'G', N'Public Relations and Strategic Communication', N'Press releases, media relations, crisis communication, campaign planning, stakeholder mapping, reputation management', N'Canva|Social analytics|Media monitoring tools', N'PR campaign|Press kit|Event communication plan|Crisis-response simulation', NULL, 7),
(@DeptMMC, N'H', N'Digital Journalism and Social Media', N'Multimedia storytelling, SEO headlines, audience analytics, platform formats, newsletters, mobile journalism', N'WordPress|Canva|Google Trends|Platform analytics', N'Digital news page|Newsletter|Data story|Social content calendar', NULL, 8),
(@DeptMMC, N'I', N'Advertising, Media Research, and Data Journalism', N'Creative briefs, audience research, media planning, survey design, statistics, charts, data verification', N'Excel|Google Forms|Datawrapper|Flourish|Power BI', N'Advertising campaign|Audience survey|Infographic|Data-driven news story', NULL, 9);

DECLARE @DeptENG INT = (SELECT Id FROM dbo.Departments WHERE Code = N'ENG');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptENG, N'A', N'Academic Writing and Composition', N'Paragraph structure, thesis statements, argument development, coherence, cohesion, paraphrasing, citation', N'Purdue OWL|Google Docs|Zotero|Mendeley', N'Portfolio of essays, reports, proposals, and revised drafts', NULL, 1),
(@DeptENG, N'B', N'Grammar, Syntax, and Linguistics', N'Parts of speech, clauses, sentence structure, morphology, phonetics, phonology, semantics, pragmatics', N'Linguistic corpora|Praat|AntConc', N'Grammar teaching materials|Language-analysis project|Corpus-based word study', NULL, 2),
(@DeptENG, N'C', N'Literature: Poetry, Drama, and Fiction', N'Close reading, genre, narrative, characterization, imagery, symbolism, theme, historical context', N'Reading journals|Academic databases', N'Literary analysis|Book reviews|Reading journal|Comparative presentation', NULL, 3),
(@DeptENG, N'D', N'Literary Criticism and Critical Theory', N'Formalism, structuralism, postcolonial, feminist, Marxist, reader-response approaches', N'Google Scholar|JSTOR/Library databases', N'Apply two critical approaches to one literary text', NULL, 4),
(@DeptENG, N'E', N'Communication, Public Speaking, and Presentation', N'Audience awareness, speech structure, pronunciation, active listening, debate, presentation', N'Debate clubs|Public speaking|Peer feedback', N'Recorded speeches|Debate portfolio|Research presentation', NULL, 5),
(@DeptENG, N'F', N'Translation and Interpretation', N'Meaning-based translation, register, cultural context, terminology, editing, localization', N'Bilingual dictionaries|Style guides', N'Bangla-English translation portfolio with commentary', NULL, 6),
(@DeptENG, N'G', N'Applied Linguistics and Language Teaching', N'Second-language acquisition, lesson planning, teaching methods, assessment, classroom management, materials design', N'CEFR resources|Quizlet|Learning platforms', N'Mini English lesson|Lesson plan|Vocabulary resource|Assessment rubric', NULL, 7),
(@DeptENG, N'H', N'Research Methods and Corpus Linguistics', N'Research questions, qualitative/quantitative methods, interviews, surveys, coding, corpus sampling, ethics', N'Google Scholar|Zotero|AntConc|Excel|SPSS', N'Study of student writing, language attitudes, media language, or bilingual communication', NULL, 8),
(@DeptENG, N'I', N'Editing, Publishing, and Digital Content', N'Copyediting, proofreading, style sheets, web writing, SEO basics, accessibility', N'WordPress|Google Docs|Style guides', N'Blog|Newsletter|Literary magazine|Editorial portfolio', NULL, 9);

DECLARE @DeptARCH INT = (SELECT Id FROM dbo.Departments WHERE Code = N'ARCH');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptARCH, N'A', N'Architectural Design Studio', N'Concept development, site response, function, circulation, spatial experience, design presentation', N'Studio sketching|Physical & digital modeling', N'Small residence|Community space|Studio|Adaptive-reuse concept', NULL, 1),
(@DeptARCH, N'B', N'Architectural Graphics and Drawing', N'Plans, sections, elevations, axonometric drawings, perspective, line weights, scale, notation', N'AutoCAD|Illustrator|Inkscape|Hand drawing', N'Complete drawing set for a small building', NULL, 2),
(@DeptARCH, N'C', N'Building Materials and Construction', N'Concrete, steel, brick, timber, glass, finishes, construction methods, detailing, material performance', N'Material libraries|CAD detailing', N'Material comparison board|Wall-section detail|Construction sequence diagram', NULL, 3),
(@DeptARCH, N'D', N'Structures for Architects', N'Load paths, structural systems, beams, columns, slabs, foundations, lateral stability', N'Excel|Structural-analysis software', N'Structural concept diagram|Preliminary structural grid', N'Real structural design and safety decisions must be checked by qualified professionals.', 4),
(@DeptARCH, N'E', N'Environmental and Climate-Responsive Design', N'Sun path, daylight, ventilation, thermal comfort, shading, energy efficiency, passive design', N'Climate Consultant|Ladybug Tools|Simulation software', N'Passive-design analysis|Shading study|Daylight comparison', NULL, 5),
(@DeptARCH, N'F', N'Building Services', N'Water supply, drainage, electrical layouts, lighting, HVAC, fire safety, vertical transportation', N'AutoCAD|Revit MEP', N'Coordinated building-services concept for a small building', NULL, 6),
(@DeptARCH, N'G', N'History and Theory of Architecture', N'Architectural movements, regional traditions, heritage, urban history, critical analysis', N'Archives|Measured drawing tools', N'Case-study presentation|Building documentation|Comparative analysis', NULL, 7),
(@DeptARCH, N'H', N'Urban Design, Landscape, and Planning', N'Urban morphology, public space, walkability, landscape, zoning, density, transport, community needs', N'QGIS|Google Earth|Illustrator|AutoCAD', N'Neighborhood mapping|Public-space redesign|Pedestrian-access study', NULL, 8),
(@DeptARCH, N'I', N'BIM, 3D Modeling, and Visualization', N'Building Information Modeling, model coordination, schedules, rendering, digital documentation', N'Revit|SketchUp|Rhino|Blender|Enscape|Twinmotion|Lumion', N'BIM model|Rendered walkthrough|Coordinated drawing package', NULL, 9),
(@DeptARCH, N'J', N'Professional Practice and Portfolio', N'Client briefs, project scope, contracts, cost awareness, presentation, teamwork, professional ethics', N'InDesign|Illustrator|Portfolio platforms', N'Curated design portfolio|Competition entry|Presentation boards', NULL, 10);

DECLARE @DeptLLB INT = (SELECT Id FROM dbo.Departments WHERE Code = N'LLB');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptLLB, N'A', N'Legal Method and Legal Research', N'Issue identification, finding legislation and cases, interpreting judgments, legal arguments, source verification', N'Official Laws Portal|Supreme Court resources|Google Scholar|University legal databases', N'Case brief|Statute analysis|Legal research memo', NULL, 1),
(@DeptLLB, N'B', N'Constitutional Law', N'Constitutional structure, fundamental rights, separation of powers, judicial review, interpretation', N'Constitutional archives|Case digests', N'Case-note portfolio|Comparative presentation', NULL, 2),
(@DeptLLB, N'C', N'Contract Law', N'Offer, acceptance, consideration, capacity, consent, breach, remedies, drafting principles', N'Drafting templates|Document review checklists', N'Analyze sample clauses|Plain-language contract checklist', NULL, 3),
(@DeptLLB, N'D', N'Criminal Law and Criminal Procedure', N'Elements of offences, criminal responsibility, evidence basics, procedure, due process, rights', N'Statute references|Case reports', N'Case analysis|Mock trial|Procedure flowchart', NULL, 4),
(@DeptLLB, N'E', N'Law of Evidence', N'Relevance, admissibility, burden/standard of proof, witness testimony, documents, evidentiary reasoning', N'Case files|Statutory codes', N'Issue-spotting exercises|Mock case file', NULL, 5),
(@DeptLLB, N'F', N'Property, Land, and Transfer of Property', N'Ownership, possession, transfer, registration, leases, mortgages, land documentation', N'Land & registration references', N'Hypothetical property transaction|Document checklist', NULL, 6),
(@DeptLLB, N'G', N'Administrative, Company, and Commercial Law', N'Government powers, administrative fairness, company formation, directors'' duties, corporate governance, commercial transactions', N'Company & regulatory filings', N'Company-law case study|Compliance checklist', NULL, 7),
(@DeptLLB, N'H', N'Labour, Family, and Human Rights Law', N'Employment rights, family-law principles, equality, human rights, access to justice, legal aid', N'Policy briefs|Legal-aid publications', N'Public legal-awareness leaflet|Policy brief', NULL, 8),
(@DeptLLB, N'I', N'International Law and Environmental Law', N'Treaties, state responsibility, international institutions, climate obligations, environmental regulation, cross-border issues', N'Treaty databases|ICJ/UN resources', N'Legal brief on a nationally relevant issue', NULL, 9),
(@DeptLLB, N'J', N'Moot Court, Advocacy, and Drafting', N'Oral submissions, legal writing, client interviewing, negotiation, mediation, professional ethics', N'Moot court|Debate|Supervised legal clinic', N'Moot memorial|Legal opinion|Contract-review exercise|Client-interview simulation', NULL, 10);

DECLARE @DeptPHARM INT = (SELECT Id FROM dbo.Departments WHERE Code = N'PHARM');
INSERT INTO dbo.DepartmentTracks (DepartmentId, TrackCode, Title, LearnTopics, ToolsAndPlatforms, Projects, TrackNote, DisplayOrder) VALUES
(@DeptPHARM, N'A', N'Pharmaceutics and Dosage Form Design', N'Tablets, capsules, liquids, suspensions, emulsions, creams, ointments, controlled release, excipients, stability, dissolution', N'Formulation literature|Compendial references', N'Literature-based formulation comparison|Dosage-form design report', N'Do not prepare or distribute medicines outside approved, supervised laboratory settings.', 1),
(@DeptPHARM, N'B', N'Pharmaceutical Chemistry and Medicinal Chemistry', N'Drug structures, functional groups, physicochemical properties, structure-activity relationships, analytical chemistry', N'PubChem|ChemDraw or alternatives|Molecular visualization', N'Drug-structure comparison|Literature presentation', NULL, 2),
(@DeptPHARM, N'C', N'Pharmacology', N'Drug mechanisms, therapeutic classes, dose-response, adverse effects, interactions, pharmacodynamics, pharmacokinetics', N'Clinical pharmacology references', N'Evidence-based drug-class comparison|Mechanism infographic', N'Never use student work to recommend, prescribe, or change anyone''s medication.', 3),
(@DeptPHARM, N'D', N'Pharmacognosy and Natural Products', N'Medicinal plants, natural-product chemistry, extraction concepts, identification, quality, evidence evaluation', N'Scientific literature databases|Botanical references', N'Medicinal-plant literature review|Evidence-quality comparison', NULL, 4),
(@DeptPHARM, N'E', N'Pharmacokinetics and Biopharmaceutics', N'Absorption, distribution, metabolism, excretion, bioavailability, half-life, clearance, compartment models', N'Excel|Python|PK simulation resources', N'Educational pharmacokinetic curve simulation using published or synthetic data', NULL, 5),
(@DeptPHARM, N'F', N'Pharmaceutical Analysis and Instrumentation', N'Titration, UV-Visible spectroscopy, chromatography, HPLC, calibration, validation, analytical quality', N'Spreadsheet/Lab data analysis', N'Calibration-curve analysis|Method comparison|Validation summary using supervised lab data', NULL, 6),
(@DeptPHARM, N'G', N'Microbiology and Immunology', N'Microorganisms, aseptic technique, microbial growth, sterilization, immunity, contamination control', N'Biosafety protocols|Literature databases', N'Antimicrobial-resistance literature report|Infection-prevention infographic', N'Microbiology laboratory work must follow approved institutional biosafety procedures.', 7),
(@DeptPHARM, N'H', N'Clinical Pharmacy and Therapeutics', N'Medication histories, medication safety, counselling principles, interactions, adherence, evidence-based therapy', N'Clinical guidelines|Interaction checkers', N'Simulated medication-review case|Patient-friendly information leaflet', N'Use fictional or anonymized cases; real patient care requires qualified supervision.', 8),
(@DeptPHARM, N'I', N'Hospital and Community Pharmacy', N'Prescription workflow, dispensing safety, inventory, cold-chain concepts, medication storage, patient communication', N'Inventory tools|Safety checklists', N'Pharmacy inventory system|Medication-safety checklist|Community awareness campaign', NULL, 9),
(@DeptPHARM, N'J', N'Quality Assurance, Regulatory Affairs, and Pharmaceutical Industry', N'GMP, GLP, quality control, documentation, validation, stability studies, regulatory submissions, pharmacovigilance', N'GMP/ICH guidelines|Excel/Dashboards', N'Mock deviation report|SOP-writing exercise|Stability-data dashboard|Pharmacovigilance simulation', NULL, 10),
(@DeptPHARM, N'K', N'Research Methods and Biostatistics', N'Study design, sampling, clinical-trial basics, ethics, descriptive statistics, hypothesis testing, critical appraisal', N'PubMed|Google Scholar|Zotero|Excel|SPSS|R or Python', N'Literature review|Research poster|Public anonymized-dataset analysis', NULL, 11);
GO

-- ============================================================================
-- 13–16. Graduate Internship Search, Multi-Company Vacancies & CV Drop Tables
-- ============================================================================
CREATE TABLE dbo.Companies (
    Id                  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Name                NVARCHAR(140)     NOT NULL,
    IndustrySector      NVARCHAR(100)     NOT NULL,
    Location            NVARCHAR(120)     NOT NULL,
    ContactEmail        NVARCHAR(160)     NOT NULL,
    WebsiteUrl          NVARCHAR(240)     NULL,
    IsVerifiedAuthority BIT               NOT NULL CONSTRAINT DF_Companies_Verified DEFAULT (1),
    CreatedAt           DATETIME2         NOT NULL CONSTRAINT DF_Companies_Created DEFAULT (SYSUTCDATETIME())
);
GO

CREATE TABLE dbo.InternshipVacancies (
    Id              INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    CompanyId       INT               NOT NULL,
    Title           NVARCHAR(150)     NOT NULL,
    DepartmentCode  NVARCHAR(20)      NOT NULL,
    RoleType        NVARCHAR(40)      NOT NULL CONSTRAINT DF_Vacancies_Role DEFAULT (N'Internship'),
    WorkMode        NVARCHAR(40)      NOT NULL CONSTRAINT DF_Vacancies_Mode DEFAULT (N'On-site'),
    Location        NVARCHAR(120)     NOT NULL,
    StipendOrSalary NVARCHAR(80)      NOT NULL CONSTRAINT DF_Vacancies_Stipend DEFAULT (N'Paid Internship'),
    RequiredSkills  NVARCHAR(300)     NOT NULL,
    Description     NVARCHAR(1200)    NOT NULL,
    Deadline        DATETIME2         NOT NULL,
    IsActive        BIT               NOT NULL CONSTRAINT DF_Vacancies_Active DEFAULT (1),
    CreatedAt       DATETIME2         NOT NULL CONSTRAINT DF_Vacancies_Created DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_InternshipVacancies_Companies FOREIGN KEY (CompanyId) REFERENCES dbo.Companies(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.InternshipApplications (
    Id             INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    VacancyId      INT               NOT NULL,
    GraduateName   NVARCHAR(120)     NOT NULL,
    GraduateEmail  NVARCHAR(160)     NOT NULL,
    DepartmentCode NVARCHAR(20)      NOT NULL,
    CvFileName     NVARCHAR(260)     NOT NULL,
    CvStoredPath   NVARCHAR(300)     NOT NULL,
    PortfolioUrl   NVARCHAR(260)     NULL,
    CoverNote      NVARCHAR(600)     NULL,
    SubmittedAt    DATETIME2         NOT NULL CONSTRAINT DF_Applications_Submitted DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_InternshipApplications_Vacancies FOREIGN KEY (VacancyId) REFERENCES dbo.InternshipVacancies(Id) ON DELETE CASCADE
);
GO

CREATE TABLE dbo.GraduateSubscriptions (
    Id               INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    GraduateEmail    NVARCHAR(160)     NOT NULL UNIQUE,
    GraduateName     NVARCHAR(120)     NOT NULL,
    PlanName         NVARCHAR(60)      NOT NULL CONSTRAINT DF_Subscriptions_Plan DEFAULT (N'Unlimited CV Drops'),
    AmountUsd        DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Subscriptions_Amount DEFAULT (10.00),
    PaymentMethod    NVARCHAR(40)      NOT NULL,
    PaymentReference NVARCHAR(80)      NOT NULL,
    IsActive         BIT               NOT NULL CONSTRAINT DF_Subscriptions_Active DEFAULT (1),
    PurchasedAt      DATETIME2         NOT NULL CONSTRAINT DF_Subscriptions_Purchased DEFAULT (SYSUTCDATETIME())
);
GO

INSERT INTO dbo.Companies (Name, IndustrySector, Location, ContactEmail, WebsiteUrl, IsVerifiedAuthority)
VALUES
    (N'NovaTech Systems',             N'Software & Cloud',                  N'Dhaka',            N'careers@novatech.example.com',    N'https://novatech.example.com', 1),
    (N'VoltGrid Energy & Automation', N'Power & Embedded Engineering',      N'Gazipur / Dhaka',  N'hr@voltgrid.example.com',         N'https://voltgrid.example.com', 1),
    (N'Apex Precision Manufacturing', N'Industrial & Supply Chain',         N'Chattogram',       N'talent@apexmfg.example.com',      N'https://apexmfg.example.com',  1),
    (N'Crescent Capital & Insights',  N'Finance, Media & Legal Advisory',   N'Dhaka',            N'internships@crescent.example.com',N'https://crescent.example.com', 1),
    (N'Healix Pharmaceuticals Ltd.',  N'Pharmaceuticals & Clinical QA',     N'Tongi / Dhaka',    N'qa-careers@healix.example.com',   N'https://healix.example.com',   1);
GO

DECLARE @CompNova INT = (SELECT Id FROM dbo.Companies WHERE Name = N'NovaTech Systems');
DECLARE @CompVolt INT = (SELECT Id FROM dbo.Companies WHERE Name = N'VoltGrid Energy & Automation');
DECLARE @CompApex INT = (SELECT Id FROM dbo.Companies WHERE Name = N'Apex Precision Manufacturing');
DECLARE @CompCres INT = (SELECT Id FROM dbo.Companies WHERE Name = N'Crescent Capital & Insights');
DECLARE @CompHeal INT = (SELECT Id FROM dbo.Companies WHERE Name = N'Healix Pharmaceuticals Ltd.');

INSERT INTO dbo.InternshipVacancies (CompanyId, Title, DepartmentCode, RoleType, WorkMode, Location, StipendOrSalary, RequiredSkills, Description, Deadline)
VALUES
    (@CompNova, N'Junior ASP.NET Core & React Intern', N'CSE', N'Internship', N'Hybrid', N'Dhaka', N'$250 / month',
     N'C#, ASP.NET Core MVC, SQL Server, React, Git',
     N'Join NovaTech''s product engineering team to build REST APIs, Razor views, and SQL Server modules alongside senior mentors.', DATEADD(DAY, 25, SYSUTCDATETIME())),

    (@CompNova, N'Applied AI & Data Science Graduate Trainee', N'CSE', N'Graduate Role', N'On-site', N'Dhaka', N'$350 / month',
     N'Python, Pandas, Scikit-learn, NLP, SQL',
     N'Work on document classification, data pipelines, and model evaluation dashboards.', DATEADD(DAY, 30, SYSUTCDATETIME())),

    (@CompVolt, N'Embedded Firmware & IoT Engineering Intern', N'EEE', N'Internship', N'On-site', N'Dhaka', N'$220 / month',
     N'Embedded C/C++, ESP32, KiCad, LTspice, Sensor Interfacing',
     N'Design smart-grid monitoring PCBs, simulate analog front-ends, and test ESP32 telemetry under senior engineer supervision.', DATEADD(DAY, 20, SYSUTCDATETIME())),

    (@CompApex, N'Operations, Six Sigma & Supply Chain Intern', N'IPE', N'Internship', N'On-site', N'Chattogram', N'$230 / month',
     N'AutoCAD, Excel Solver, Power BI, DMAIC, Line Balancing',
     N'Assist production planners with assembly-line balancing, defect Pareto dashboards, and inventory optimization.', DATEADD(DAY, 28, SYSUTCDATETIME())),

    (@CompCres, N'Financial Modeling & Business Analytics Intern', N'BBA', N'Internship', N'Hybrid', N'Dhaka', N'$210 / month',
     N'Excel Modeling, NPV/IRR, Power BI, Market Research',
     N'Support corporate valuation workbooks, industry trend briefs, and executive KPI reporting.', DATEADD(DAY, 22, SYSUTCDATETIME())),

    (@CompCres, N'Digital Content, PR & Editorial Intern', N'MMC', N'Internship', N'Remote', N'Remote', N'$180 / month',
     N'News & Feature Writing, DaVinci Resolve, Canva, Datawrapper',
     N'Produce multimedia newsletters, short-form campaign videos, and data-driven stories.', DATEADD(DAY, 18, SYSUTCDATETIME())),

    (@CompCres, N'Technical Writing & Editorial Associate', N'ENG', N'Graduate Role', N'Hybrid', N'Dhaka', N'$240 / month',
     N'Copyediting, Academic/Technical Writing, Translation, Zotero',
     N'Edit research reports, client proposals, and bilingual English-Bangla publications.', DATEADD(DAY, 26, SYSUTCDATETIME())),

    (@CompApex, N'BIM & Sustainable Architecture Trainee', N'ARCH', N'Internship', N'On-site', N'Dhaka', N'$220 / month',
     N'Revit, AutoCAD, SketchUp, Climate Analysis, Detailing',
     N'Assist senior architects with BIM coordination models, daylight studies, and presentation drawing sets.', DATEADD(DAY, 32, SYSUTCDATETIME())),

    (@CompCres, N'Corporate Compliance & Legal Research Intern', N'LLB', N'Internship', N'On-site', N'Dhaka', N'$200 / month',
     N'Statutory Research, Contract Review, Case Briefing, Legal Drafting',
     N'Support corporate legal counsel with compliance checklists, contract clause reviews, and case memos under supervision.', DATEADD(DAY, 24, SYSUTCDATETIME())),

    (@CompHeal, N'Pharmaceutical QA & Regulatory Affairs Intern', N'PHARM', N'Internship', N'On-site', N'Tongi / Dhaka', N'$230 / month',
     N'GMP/GLP Documentation, HPLC Concepts, SOP Writing, Biostatistics',
     N'Train alongside QA specialists on stability-data dashboards, deviation documentation, and regulatory dossiers.', DATEADD(DAY, 27, SYSUTCDATETIME()));
GO
