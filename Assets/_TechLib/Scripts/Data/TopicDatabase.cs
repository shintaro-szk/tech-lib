using System.Collections.Generic;

namespace TechLib
{
    /// <summary>
    /// All educational content. Add a topic to a category list and it is automatically
    /// part of the game. Topics are served in order: level 1 of every category first,
    /// then level 2, and so on, so content moves from basic to advanced.
    /// </summary>
    public static partial class TopicDatabase
    {
        public static readonly List<TopicData> All = new List<TopicData>();
        static readonly Dictionary<Category, List<TopicData>> perCategory = new Dictionary<Category, List<TopicData>>();

        static TopicDatabase()
        {
            foreach (Category c in System.Enum.GetValues(typeof(Category)))
                perCategory[c] = new List<TopicData>();

            Build(Category.BasicIT, new[]
            {
                new TopicData("bits-bytes", "Bits and Bytes",
                  new[] { "I keep hearing 'megabytes' and 'gigabytes'. How do computers measure data?", "Do you have a book about how computers count and store information?" },
                  "Computers store everything as bits. A bit is a single 0 or 1. Eight bits make one byte, which is enough to store one character such as the letter A. Bigger units follow: kilobyte (KB), megabyte (MB), gigabyte (GB) and terabyte (TB), each roughly 1,000 times larger than the one before.",
                  "A bit is the smallest unit of data, and 8 bits make a byte. File sizes, memory and storage are all measured in bytes and their larger multiples (KB, MB, GB, TB).",
                  "How many bits are in one byte?", new[] { "4", "8", "16" }, 1),
                new TopicData("hardware-software", "Hardware and Software",
                  new[] { "What's the difference between the physical parts of a computer and the programs on it?", "I need a book that explains hardware versus software." },
                  "Hardware is every physical part of a computer you can touch: the keyboard, monitor, processor and drives. Software is the set of instructions that tells the hardware what to do, such as web browsers, games and operating systems. A computer needs both to be useful.",
                  "Hardware is the part you can touch, like the screen and the keyboard. Software is the set of programs that tells the hardware what to do. A computer needs both to work.",
                  "Which of these is software?", new[] { "A keyboard", "A web browser", "A monitor" }, 1),
                new TopicData("operating-systems", "Operating Systems",
                  new[] { "What is Windows, really? Something has to run everything else on my laptop.", "Is there a book about what an operating system does?" },
                  "An operating system (OS) is the main software that manages a computer. It controls the hardware, runs other programs, manages files and memory, and gives you a user interface. Common examples are Windows, macOS, Linux, Android and iOS.",
                  "The OS sits between you, your programs and the hardware. Without it you would have to control every piece of hardware by hand.",
                  "What is the main job of an operating system?", new[] { "Manage hardware and run programs", "Design websites", "Store emails online" }, 0),
                new TopicData("files-storage", "Files and Storage",
                  new[] { "How do I keep my documents organized? I have files everywhere!", "I'd like to learn about files, folders and where data is saved." },
                  "Data is saved as files, and files are organized in folders. A file name usually ends with an extension, like .txt, .jpg or .pdf, which tells the computer what type of file it is. Files can be stored locally on a drive or in the cloud on remote servers.",
                  "Folders keep files organized, and extensions tell your computer which program can open each file. Cloud storage lets you reach files from many devices.",
                  "What does the extension in 'report.pdf' tell you?", new[] { "The file's size", "The file's type or format", "Who created it" }, 1),
                new TopicData("cyber-basics", "Cybersecurity Basics",
                  new[] { "I got a weird email asking for my password. How do I stay safe online?", "Do you have anything on protecting yourself from hackers?" },
                  "Cybersecurity is the practice of protecting systems and data. Use long, unique passwords, turn on two-factor authentication, keep software updated and be careful with unknown links. Phishing is when an attacker pretends to be someone trustworthy to trick you into giving away private information.",
                  "Many attacks go after people instead of machines. A strong password for each account, two-factor sign-in, regular updates and a second look at strange messages block most of them.",
                  "What is phishing?", new[] { "Tricking people into revealing private information", "A type of fast internet connection", "Deleting old files" }, 0),
            });

            Build(Category.ComputerSystems, new[]
            {
                new TopicData("cpu", "The CPU",
                  new[] { "What part of the computer actually does all the calculating?", "I'm curious about the processor. Which book covers it?" },
                  "The central processing unit (CPU) carries out the instructions of programs. It performs calculations and decisions billions of times per second. Its speed is measured in gigahertz (GHz), and modern CPUs have multiple cores so they can work on several tasks at the same time.",
                  "The CPU is the computer's brain. More cores let it do more tasks in parallel, while a higher clock speed lets each core work faster.",
                  "What is the CPU often called?", new[] { "The memory of the computer", "The power supply", "The brain of the computer" }, 2),
                new TopicData("ram", "RAM and Memory",
                  new[] { "My computer slows down when I open too many programs. Why?", "Can I read about computer memory, the short-term kind?" },
                  "Random Access Memory (RAM) is the fast, temporary workspace of a computer. Programs and files you are using are loaded into RAM so the CPU can reach them quickly. RAM is volatile, which means its contents disappear when the power is turned off.",
                  "RAM is short-term memory: fast but temporary. When it fills up, the computer slows down because it has to use slower storage as extra space.",
                  "What happens to data in RAM when the computer is turned off?", new[] { "It is saved forever", "It is lost", "It moves to the CPU" }, 1),
                new TopicData("storage-devices", "HDD vs SSD",
                  new[] { "I'm buying a new laptop. Should I get a hard drive or one of those newer drives?", "Do you have a book comparing types of long-term storage?" },
                  "A hard disk drive (HDD) stores data on spinning magnetic platters and is cheap for its size. A solid state drive (SSD) stores data on flash memory chips with no moving parts, so it is faster, quieter and harder to damage, but it usually costs more per gigabyte.",
                  "Both HDDs and SSDs keep data when powered off. SSDs boot and load programs much faster, while HDDs offer cheap bulk storage.",
                  "Which is generally faster and has no moving parts?", new[] { "HDD", "SSD", "Floppy disk" }, 1),
                new TopicData("motherboard-io", "Motherboard and I/O Devices",
                  new[] { "What connects all the computer parts together inside the case?", "I want to learn about input and output devices." },
                  "The motherboard is the main circuit board that connects the CPU, RAM, storage and other components. Input devices send data into the computer, such as a keyboard, mouse or microphone. Output devices present data to you, such as a monitor, speakers or printer.",
                  "The motherboard is the backbone that lets every part communicate. Input devices feed information in; output devices show or play the results.",
                  "Which of these is an output device?", new[] { "Mouse", "Microphone", "Printer" }, 2),
                new TopicData("fetch-execute", "How a CPU Runs Instructions",
                  new[] { "What does a processor do step by step when it runs a program?", "Is there a deeper book on the CPU's instruction cycle?" },
                  "A CPU repeats a loop called the instruction cycle. First it fetches the next instruction from memory. Then it decodes the instruction to work out what it means. Finally it executes the instruction, for example adding two numbers. Then the cycle starts again, billions of times per second.",
                  "Every program, no matter how complex, is carried out as a very long series of fetch, decode and execute steps.",
                  "What are the three steps of the CPU instruction cycle?", new[] { "Fetch, decode, execute", "Read, write, delete", "Boot, load, shut down" }, 0),
            });

            Build(Category.Programming, new[]
            {
                new TopicData("variables", "Variables and Data Types",
                  new[] { "I'm starting to code. How does a program remember values?", "I need a beginner book about storing numbers and text in code." },
                  "A variable is a named place in memory that stores a value. Every value has a data type. Common types include integers for whole numbers, floats for decimals, strings for text and booleans for true or false. The type decides what you can do with the value.",
                  "A variable is a named box for data. Pick the data type that fits the value, for example a whole number for an age or text for a name.",
                  "Which data type best stores the value 3.14?", new[] { "Integer", "Float (decimal)", "Boolean" }, 1),
                new TopicData("control-flow", "Conditionals and Loops",
                  new[] { "How do programs make decisions and repeat things?", "Do you have something about if statements and repeating code?" },
                  "Conditionals let a program choose a path: an if statement runs code only when a condition is true, and else handles the other case. Loops repeat code. A for loop repeats a set number of times, and a while loop repeats as long as a condition stays true.",
                  "Conditionals and loops are the control flow of a program. With just these, programs can react to data and repeat work without copying code.",
                  "Which structure repeats code several times?", new[] { "A loop", "An if statement", "A comment" }, 0),
                new TopicData("functions", "Functions",
                  new[] { "My code is getting really long and repetitive. How do I organize it?", "I'd like to read about reusable blocks of code." },
                  "A function is a named block of code that performs one task. You can call it whenever you need it, pass in values called parameters, and get a result back as a return value. With functions you do not write the same code twice, and the code is easier to read and to fix.",
                  "Write the code once in a function, then call it wherever you need it. When something breaks, you fix it in one place.",
                  "Why do programmers use functions?", new[] { "To make the program slower", "To hide errors", "To reuse code by giving it a name" }, 2),
                new TopicData("oop", "Object-Oriented Programming (OOP)",
                  new[] { "I want to know about OOP. Classes, objects, all that.", "Is there a book on organizing code around objects?" },
                  "Object-Oriented Programming (OOP) organizes code into objects that combine data and behavior. A class is a blueprint, and an object is one instance made from it. The four main ideas are encapsulation (hiding internal details), abstraction (exposing only what is needed), inheritance (reusing a parent class) and polymorphism (one interface, many forms).",
                  "OOP models real things as objects. For example, a Car class can define wheels and a Drive method, and every car object you create follows that blueprint.",
                  "In OOP, what is a class?", new[] { "A single variable", "A blueprint for creating objects", "A type of loop" }, 1),
                new TopicData("algorithms-bigo", "Algorithms and Big O",
                  new[] { "How do programmers decide whether one solution is faster than another?", "I'd like a book about algorithm efficiency." },
                  "An algorithm is a step-by-step procedure for solving a problem. Big O notation describes how an algorithm's running time or memory grows as the input gets larger. O(1) is constant, O(n) grows linearly, and O(n squared) grows much faster. Searching a sorted list with binary search is O(log n).",
                  "Big O compares algorithms by how their work grows with the input, not by how fast one computer is. A better algorithm often helps more than faster hardware.",
                  "What does Big O notation describe?", new[] { "How an algorithm's cost grows with input size", "How many lines the code has", "The color theme of an editor" }, 0),
            });

            Build(Category.ProgrammingLanguages, new[]
            {
                new TopicData("compiled-interpreted", "Compiled vs Interpreted Languages",
                  new[] { "How does the computer understand the code I type?", "Do you have a book about how programming languages get translated?" },
                  "Computers only understand machine code, so source code must be translated. A compiled language is translated all at once into an executable before it runs, which is usually fast. An interpreted language is translated line by line while it runs, which is flexible and quick to test. Some languages use a mix of both.",
                  "Compiled languages like C and C++ favor speed; interpreted languages like Python favor convenience. Many modern languages compile to an intermediate form first.",
                  "Which kind of language is translated line by line while running?", new[] { "Compiled", "Interpreted", "Binary only" }, 1),
                new TopicData("python", "Python",
                  new[] { "Which language is easy for beginners and used for data science?", "I'd like a book about Python." },
                  "Python is a popular language known for readable code. Instead of curly braces, it uses indentation to define blocks. It is used for web development, automation, data science and artificial intelligence. A simple program can be as short as: print('Hello, world!')",
                  "Python code reads almost like plain English, so many schools teach it first. It also has libraries for data, websites and AI, so professionals use it every day.",
                  "What does Python use to define code blocks?", new[] { "Curly braces", "Indentation", "Semicolons" }, 1),
                new TopicData("javascript", "JavaScript",
                  new[] { "Which language makes web pages interactive?", "Do you have a book about JavaScript?" },
                  "JavaScript is the programming language of the web. It runs inside web browsers to make pages interactive, such as menus, forms and games, and with Node.js it can also run on servers. Despite the similar name, it is not related to Java.",
                  "Every modern browser can run JavaScript. Together with HTML for structure and CSS for style, it forms the core of front-end web development.",
                  "Where does JavaScript commonly run?", new[] { "In web browsers", "Only inside printers", "Only in the BIOS" }, 0),
                new TopicData("csharp", "C#",
                  new[] { "I want to make games in Unity. What language does it use?", "Do you have a book about C-sharp?" },
                  "C# (pronounced 'C sharp') is a modern, object-oriented language created by Microsoft for the .NET platform. It is statically typed, meaning variable types are checked before the program runs. C# is widely used for desktop apps, web services and game development, especially with the Unity engine.",
                  "Unity scripts are written in C#, so most Unity game developers learn it. It is also used for Windows apps and web servers.",
                  "Which game engine uses C# for scripting?", new[] { "Microsoft Paint", "Google Maps", "Unity" }, 2),
                new TopicData("sql", "SQL",
                  new[] { "How do I ask a database for information?", "Is there a book on the language used to query databases?" },
                  "SQL (Structured Query Language) is used to work with relational databases that store data in tables of rows and columns. SELECT reads data, INSERT adds rows, UPDATE changes them and DELETE removes them. A WHERE clause filters which rows are affected, for example: SELECT name FROM students WHERE age > 18;",
                  "SQL is declarative: you describe what data you want, and the database decides how to get it.",
                  "Which SQL command reads data from a table?", new[] { "INSERT", "SELECT", "FORMAT" }, 1),
            });

            Build(Category.Networking, new[]
            {
                new TopicData("lan-wan", "LANs and WANs",
                  new[] { "How are computers in one building connected to each other?", "I'd like a book about types of computer networks." },
                  "A network connects computers so they can share data and resources. A Local Area Network (LAN) covers a small area such as a home, school or office. A Wide Area Network (WAN) connects networks across cities or countries. The internet is the largest WAN in the world.",
                  "Networks are classified by size. Your home Wi-Fi is a LAN, and it connects to the internet through your internet service provider.",
                  "Which network covers the largest area?", new[] { "LAN", "WAN", "Bluetooth" }, 1),
                new TopicData("ip-address", "IP Addresses",
                  new[] { "How does the internet know which device is mine?", "Do you have anything about addresses for computers?" },
                  "An IP address is a unique number that identifies a device on a network, like a home address for data. IPv4 addresses look like 192.168.1.10, while the newer IPv6 format is much longer so that there are enough addresses for every device. Private addresses are used inside a LAN, and public addresses are used on the internet.",
                  "Data packets use IP addresses to find their destination. IPv6 was created because IPv4 ran out of addresses.",
                  "What does an IP address do?", new[] { "Identifies a device on a network", "Speeds up the CPU", "Encrypts files" }, 0),
                new TopicData("dns", "DNS",
                  new[] { "How does typing a website name take me to the right server?", "Is there a book on the internet's phone book?" },
                  "The Domain Name System (DNS) translates human-friendly names like example.com into IP addresses that computers use. When you visit a site, your device asks a DNS server for the address, then connects to it. Without DNS, you would have to remember numbers for every website.",
                  "DNS is often called the phone book of the internet. Results are cached so repeated visits are faster.",
                  "What does DNS do?", new[] { "Blocks viruses", "Compresses images", "Translates domain names into IP addresses" }, 2),
                new TopicData("http-web", "HTTP and the Web",
                  new[] { "What actually happens when I load a web page?", "I need a book on how browsers and servers talk." },
                  "The web works on a request and response model. Your browser sends an HTTP request to a web server, and the server sends back a response containing the page. HTTPS adds encryption so that nobody can read or change the data on the way. Status codes tell you the result: 200 means OK and 404 means not found.",
                  "HTTP is the language browsers and servers speak. HTTPS is HTTP plus encryption, protecting passwords and personal data.",
                  "What does the 'S' in HTTPS stand for?", new[] { "Speed", "Secure", "Server" }, 1),
                new TopicData("tcp-udp", "TCP and UDP",
                  new[] { "Why is a video call different from downloading a file in how data is sent?", "Do you have a book about network transport protocols?" },
                  "TCP (Transmission Control Protocol) sets up a connection and makes sure every packet arrives in order, resending anything lost. This makes it reliable and suitable for web pages and file downloads. UDP (User Datagram Protocol) sends packets without checking, which is faster and ideal for live video, voice calls and online games where speed matters more than perfection.",
                  "TCP checks that every packet arrives and sends missing ones again, which costs some speed. UDP skips those checks, so video calls and online games use it to stay fast.",
                  "Which protocol checks that data arrives reliably?", new[] { "UDP", "TCP", "Neither" }, 1),
            });

            Build(Category.ITChallenge, new[]
            {
                new TopicData("binary-counting", "Binary Counting Challenge",
                  new[] { "Can you teach me how to read numbers made only of ones and zeros?", "I want to practice converting binary to decimal." },
                  "Binary is a base-2 number system that uses only 0 and 1. Each position is a power of two, from right to left: 1, 2, 4, 8, 16 and so on. To convert, add up the values where there is a 1. For example, 1011 equals 8 + 0 + 2 + 1 = 11.",
                  "Computers store every number, letter and picture as 0s and 1s. You will convert binary to decimal again in networking and memory topics.",
                  "What is binary 101 in decimal?", new[] { "3", "5", "7" }, 1),
                new TopicData("debugging", "Debugging Strategies",
                  new[] { "My program keeps crashing and I can't find why. Where do I begin?", "Do you have a book about hunting down bugs?" },
                  "Debugging is finding and fixing errors in code. Start by reproducing the bug reliably and reading the error message carefully. Then narrow down the cause: print values, use a debugger with breakpoints, and test small parts of the code in isolation. Change one thing at a time and re-test.",
                  "Read the error message and make the bug happen again before you change anything. Many bugs show up once you watch what the code really does, step by step.",
                  "What is a good first step when a program has a bug?", new[] { "Reproduce the problem and read the error message", "Delete all the code", "Ignore it" }, 0),
                new TopicData("git", "Version Control with Git",
                  new[] { "How do teams work on the same code without overwriting each other?", "I'd like to learn how to track changes to my project." },
                  "Version control records the history of a project. Git is the most popular system. A repository stores your files and history, a commit saves a snapshot of your changes with a message, and a branch lets you work on a feature separately before merging it back. Services like GitHub host repositories online so teams can collaborate.",
                  "Git keeps every saved version of your project, so you can go back when something breaks. Short commits with clear messages make the history easy to read.",
                  "What does a Git commit do?", new[] { "Deletes the repository", "Speeds up the internet", "Saves a snapshot of your changes" }, 2),
                new TopicData("encryption", "Encryption",
                  new[] { "How do apps keep my messages private while they travel across the internet?", "Is there a book about scrambling data so only the right person can read it?" },
                  "Encryption converts readable data (plaintext) into scrambled data (ciphertext) using an algorithm and a key. Symmetric encryption uses the same key to lock and unlock. Asymmetric encryption uses a public key to encrypt and a private key to decrypt, which lets strangers communicate securely. HTTPS and messaging apps rely on it.",
                  "Encryption protects confidentiality. Even if someone intercepts encrypted data, it is useless without the key.",
                  "What does encryption do to data?", new[] { "Makes it larger", "Scrambles it so only authorized parties can read it", "Deletes it" }, 1),
                new TopicData("cloud", "Cloud Computing",
                  new[] { "Everyone says 'the cloud'. What is it actually?", "I'd like a book about renting computing power over the internet." },
                  "Cloud computing means using remote servers over the internet instead of your own hardware. Providers rent out storage, computing power and software on demand. Service models include IaaS (infrastructure), PaaS (platform) and SaaS (software as a service). Companies like it because they can grow fast and pay only for what they use, but an outage or a data leak at the provider affects them too.",
                  "The cloud is just someone else's computers, rented when you need them. A small team can serve many users without buying its own servers.",
                  "What is cloud computing?", new[] { "Computers that only work in rainy weather", "A kind of keyboard", "Using remote servers over the internet for storage and computing" }, 2),
            });

            BuildAdvancedTopics();   // TopicDatabase.Advanced.cs (levels 6-10)
            AddExtraFollowUps();     // TopicDatabase.Advanced.cs

            foreach (var list in perCategory.Values)
                for (int i = 0; i < list.Count; i++) list[i].Level = i + 1;

            // Progression: level 1 of every category, then level 2, ... (basic -> advanced)
            int levels = 0;
            foreach (var list in perCategory.Values)
                if (list.Count > levels) levels = list.Count;
            for (int level = 0; level < levels; level++)
                foreach (Category c in System.Enum.GetValues(typeof(Category)))
                    if (level < perCategory[c].Count)
                        All.Add(perCategory[c][level]);
        }

        static void Build(Category category, TopicData[] topics)
        {
            foreach (var t in topics)
            {
                t.Category = category;
                perCategory[category].Add(t);
            }
        }

        public static IReadOnlyList<TopicData> ByCategory(Category c) { return perCategory[c]; }

        /// <summary>
        /// Catalog search: every word of the query must appear in the title or book text.
        /// Topics with more words in the title come first; topics with the same score keep the library order.
        /// </summary>
        public static List<TopicData> Search(string query)
        {
            string[] words = query.ToLowerInvariant().Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            var results = new List<TopicData>();
            var scores = new List<int>();

            foreach (var topic in All)
            {
                string title = topic.Title.ToLowerInvariant();
                string text = topic.BookText.ToLowerInvariant();
                bool allFound = true;
                int titleHits = 0;
                foreach (string w in words)
                {
                    bool inTitle = title.Contains(w);
                    if (inTitle) titleHits++;
                    if (!inTitle && !text.Contains(w))
                    {
                        allFound = false;
                        break;   // one missing word is enough: skip this topic
                    }
                }
                if (!allFound) continue;

                // insertion sort: put the topic after every result with the same or a higher score
                int pos = results.Count;
                while (pos > 0 && scores[pos - 1] < titleHits) pos--;
                results.Insert(pos, topic);
                scores.Insert(pos, titleHits);
            }
            return results;
        }

        /// <summary>The topic with this id, or null.</summary>
        public static TopicData Find(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var topic in All)
            {
                if (string.Equals(topic.Id, id, System.StringComparison.Ordinal)) return topic;
            }
            return null;
        }
    }
}
