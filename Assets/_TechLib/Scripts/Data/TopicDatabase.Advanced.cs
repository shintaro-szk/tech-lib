namespace TechLib
{
    /// <summary>Levels 6-10 of every category, and extra follow-up questions for every topic.</summary>
    public static partial class TopicDatabase
    {
        static void BuildAdvancedTopics()
        {
            Build(Category.BasicIT, new[]
            {
                new TopicData("troubleshooting", "Troubleshooting Basics",
                  new[] { "My computer is acting strange. Is there a step-by-step way to fix problems?", "Do you have a guide on fixing common computer problems?" },
                  "Troubleshooting is a methodical way to solve problems. First identify the problem and what changed recently. Then try the simplest fixes: restart the device, check cables and connections, and update software. Change one thing at a time, test after each change, and write down what worked so you can fix it faster next time.",
                  "Restarting clears whatever is stuck in memory, so it fixes more problems than people expect. If it does not, change one thing at a time and write down what you tried.",
                  "What is often the simplest first fix to try?", new[] { "Buy a new computer", "Restart the device", "Delete the operating system" }, 1)
                  .Q("Why change only one thing at a time?", new[] { "So you know which change fixed the problem", "Because computers can only change one thing", "It is faster" }, 0),
                new TopicData("backups", "Backups",
                  new[] { "I lost all my photos when my laptop broke. How do I prevent that next time?", "Do you have a book on keeping copies of important files?" },
                  "A backup is a copy of your data stored somewhere else so you can restore it if the original is lost. A popular rule is 3-2-1: keep 3 copies of your data, on 2 different types of storage, with 1 copy off-site, such as in the cloud. Backups should be automatic and tested regularly.",
                  "Drives fail, phones get lost and ransomware locks files. If you have a backup and you tested it, you can get your files back.",
                  "In the 3-2-1 backup rule, how many copies should be off-site?", new[] { "1", "2", "3" }, 0)
                  .Q("Why should you test your backups?", new[] { "To make them bigger", "To make sure you can actually restore the data", "Testing deletes the backup" }, 1),
                new TopicData("open-source", "Software Licenses and Open Source",
                  new[] { "Is it legal to use and change free programs I find online?", "I'd like to learn about software licenses." },
                  "A software license is a legal agreement that says how a program may be used. Proprietary software keeps its source code private and limits copying. Open-source software publishes its source code so anyone can study, change and share it under the license terms. Linux, Firefox and Python are well-known open-source projects.",
                  "Free to download does not always mean free to reuse. Always check the license before copying or redistributing software.",
                  "What makes software open source?", new[] { "It costs nothing", "Its source code is published for anyone to study and modify", "It only runs online" }, 1)
                  .Q("Which of these is an open-source project?", new[] { "Linux", "A paid photo editor with private code", "A bank's internal system" }, 0),
                new TopicData("file-compression", "File Compression",
                  new[] { "How do ZIP files make things smaller?", "Do you have a book about shrinking file sizes?" },
                  "Compression reduces file size by encoding data more efficiently. Lossless compression, used by ZIP and PNG, keeps every bit so the original can be restored perfectly. Lossy compression, used by JPEG and MP3, removes details people are unlikely to notice, which makes files much smaller but cannot be fully undone.",
                  "Use lossless compression for documents and code, and lossy compression for photos, music and video when small size matters more than perfect quality.",
                  "Which type of compression can restore the original perfectly?", new[] { "Lossy", "Lossless", "Both lose data" }, 1)
                  .Q("Which format uses lossy compression?", new[] { "ZIP", "PNG", "JPEG" }, 2),
                new TopicData("digital-citizenship", "Digital Citizenship and Ethics",
                  new[] { "How should people behave responsibly online?", "Is there a book about ethics in technology?" },
                  "Digital citizenship means using technology responsibly. It includes respecting others online, protecting your own and other people's privacy, giving credit for content you use, and thinking before you share. Computer ethics also asks harder questions, such as who may use our data and whether everyone can use the same technology.",
                  "Be as respectful and honest online as you are in person. Posts and photos can stay online for years, even after you delete them.",
                  "What does giving credit for content you use respect?", new[] { "The creator's work and rights", "Your internet speed", "The size of the file" }, 0)
                  .Q("What is a digital footprint?", new[] { "A USB drive", "The trail of data you leave online", "A type of keyboard" }, 1),
            });

            Build(Category.ComputerSystems, new[]
            {
                new TopicData("gpu", "The GPU",
                  new[] { "What part makes games and videos look smooth?", "Do you have a book on graphics cards?" },
                  "A graphics processing unit (GPU) is a processor designed to handle many simple calculations at the same time. That makes it ideal for drawing 3D graphics, editing video and training artificial intelligence models. A GPU has its own fast memory called VRAM. It can be built into the CPU (integrated) or be a separate card (dedicated).",
                  "A CPU has a few strong cores, and a GPU has thousands of small ones. That is why GPUs are good at graphics and at training AI models.",
                  "What is a GPU especially good at?", new[] { "Many calculations in parallel", "Storing files permanently", "Connecting to Wi-Fi" }, 0)
                  .Q("What is the GPU's own memory called?", new[] { "ROM", "VRAM", "BIOS" }, 1),
                new TopicData("psu-cooling", "Power Supply and Cooling",
                  new[] { "My PC keeps shutting down when it gets hot. Why?", "I'd like to learn about powering and cooling a computer." },
                  "The power supply unit (PSU) converts electricity from the wall into the stable voltages components need. Its capacity is measured in watts. Components produce heat while working, so computers use fans, heatsinks and sometimes liquid cooling to move heat away. When parts overheat, they slow themselves down or shut off to avoid damage.",
                  "Dust blocks the air that cools the parts, so the computer gets hot. Cleaning the fans and vents now and then prevents this.",
                  "What unit measures a power supply's capacity?", new[] { "Gigabytes", "Watts", "Hertz" }, 1)
                  .Q("What can happen when a CPU overheats?", new[] { "It speeds up", "It slows down or shuts off", "It gains more cores" }, 1),
                new TopicData("bios-boot", "BIOS, UEFI and Booting",
                  new[] { "What happens between pressing the power button and seeing the desktop?", "Do you have a book about how a computer starts up?" },
                  "When you power on a computer, firmware called BIOS or its modern replacement UEFI runs first. It performs a power-on self test (POST) to check the hardware, then finds a bootable drive and loads the bootloader. The bootloader starts the operating system kernel, which loads drivers and finally shows the login screen.",
                  "Booting is a chain where each step loads the next one. UEFI adds features such as Secure Boot, which blocks untrusted startup code.",
                  "What does POST stand for?", new[] { "Power-On Self Test", "Program Output System Tool", "Primary Operating Storage Table" }, 0)
                  .Q("What runs first when the computer turns on?", new[] { "The web browser", "The BIOS/UEFI firmware", "The game launcher" }, 1),
                new TopicData("cache", "Cache Memory",
                  new[] { "Why is there memory inside the processor itself?", "I'm curious about CPU cache. Which book covers it?" },
                  "Cache is a tiny, very fast memory inside or near the CPU. It stores copies of data the CPU is likely to need soon, so it does not have to wait for slower RAM. Cache comes in levels: L1 is the smallest and fastest, L2 is larger, and L3 is shared between cores. A cache hit is fast; a cache miss means fetching from RAM.",
                  "The memory hierarchy goes from small and fast (registers, cache) to large and slow (RAM, SSD, HDD). Good software keeps frequently used data close together to benefit from cache.",
                  "Which cache level is the smallest and fastest?", new[] { "L1", "L2", "L3" }, 0)
                  .Q("What is a cache miss?", new[] { "Data found in cache", "Data not in cache, so it must come from slower memory", "A broken CPU" }, 1),
                new TopicData("virtualization", "Virtualization",
                  new[] { "How can one computer run several operating systems at once?", "Do you have a book about virtual machines?" },
                  "Virtualization lets one physical computer act like several separate computers called virtual machines (VMs). Software called a hypervisor divides the CPU, memory and storage between them. Each VM runs its own operating system in isolation. Containers, like Docker, are a lighter approach that share the host's kernel but isolate applications.",
                  "Virtualization powers cloud computing: providers run thousands of VMs on shared hardware and rent them out.",
                  "What software manages virtual machines?", new[] { "A hypervisor", "A spreadsheet", "A compiler" }, 0)
                  .Q("How do containers differ from virtual machines?", new[] { "Containers share the host's kernel and are lighter", "Containers need more hardware", "Containers cannot run apps" }, 0),
            });

            Build(Category.Programming, new[]
            {
                new TopicData("arrays-lists", "Arrays and Lists",
                  new[] { "How do I store a whole group of values, like a class list, in code?", "I need a book about arrays." },
                  "An array stores many values of the same type in one variable, in order. Each item has an index, and most languages start counting at 0, so the first item is array[0]. Arrays usually have a fixed size, while lists (dynamic arrays) can grow and shrink. Loops are often used to go through every item.",
                  "Arrays let you handle thousands of values with the same few lines of code. Remember: the last index is length minus one.",
                  "In most languages, what is the index of the first item in an array?", new[] { "0", "1", "-1" }, 0)
                  .Q("An array has 5 items. What is the last index?", new[] { "5", "4", "6" }, 1),
                new TopicData("stacks-queues", "Stacks and Queues",
                  new[] { "How does the undo button remember what I did?", "Do you have a book on stacks and queues?" },
                  "Stacks and queues are data structures that control order. A stack is Last In, First Out (LIFO), like a pile of plates: you add and remove from the top. Undo features and function calls use stacks. A queue is First In, First Out (FIFO), like a line at a counter. Printers and task schedulers use queues.",
                  "Choosing the right data structure makes a program simpler and faster. This library's patron line is a queue!",
                  "Which structure is Last In, First Out?", new[] { "Queue", "Stack", "Array" }, 1)
                  .Q("Which data structure fits a line of patrons waiting at a desk?", new[] { "Stack", "Queue", "Tree" }, 1),
                new TopicData("recursion", "Recursion",
                  new[] { "Can a function call itself? That sounds like it would never end.", "I'd like a book about recursion." },
                  "Recursion is when a function solves a problem by calling itself on a smaller version of the problem. Every recursive function needs a base case that stops the calls, and a recursive case that moves toward it. For example, factorial(n) = n * factorial(n - 1), with factorial(1) = 1 as the base case. Without a base case, the program runs out of stack memory.",
                  "Recursion fits problems that contain smaller copies of themselves, like folders inside folders or tree structures.",
                  "What stops a recursive function from running forever?", new[] { "A base case", "A comment", "A faster CPU" }, 0)
                  .Q("What error happens with endless recursion?", new[] { "Stack overflow", "Syntax highlight", "Disk full" }, 0),
                new TopicData("error-handling", "Error Handling",
                  new[] { "How do programs avoid crashing when something unexpected happens?", "Is there a book about exceptions and errors in code?" },
                  "Errors happen. A file can be missing, the network can drop, or a user can type something unexpected. Many languages use exceptions to signal problems. A try block contains code that might fail, and a catch block handles the error gracefully, such as showing a friendly message. A finally block runs cleanup code either way. Validating input early prevents many errors.",
                  "Catch the error and show a clear message, so the program keeps running instead of crashing.",
                  "Which block handles an error after it happens?", new[] { "try", "catch", "loop" }, 1)
                  .Q("When does a finally block run?", new[] { "Only on errors", "Only on success", "Whether or not an error happened" }, 2),
                new TopicData("sorting", "Sorting Algorithms",
                  new[] { "How does a computer put a list in alphabetical order?", "Do you have a book on sorting algorithms?" },
                  "Sorting arranges data in order. Bubble sort repeatedly swaps neighboring items that are out of order; it is simple but slow, O(n squared). Merge sort splits the list in halves, sorts each half and merges them, running in O(n log n). Quick sort picks a pivot and partitions around it and is very fast on average. Sorted data makes searching much faster.",
                  "For a few items any sorting algorithm works. For a long list, a fast one like merge sort saves a lot of time.",
                  "What is merge sort's typical time complexity?", new[] { "O(n log n)", "O(1)", "O(n squared)" }, 0)
                  .Q("Which sort repeatedly swaps neighboring items?", new[] { "Merge sort", "Bubble sort", "Quick sort" }, 1),
            });

            Build(Category.ProgrammingLanguages, new[]
            {
                new TopicData("html-css", "HTML and CSS",
                  new[] { "How are web pages built? What gives them their layout and colors?", "I'd like a book about HTML and CSS." },
                  "HTML (HyperText Markup Language) describes the structure of a web page using tags, such as <h1> for headings, <p> for paragraphs and <a> for links. CSS (Cascading Style Sheets) controls how it looks: colors, fonts, spacing and layout. HTML and CSS are not programming languages in the usual sense, but they work with JavaScript to build every website.",
                  "HTML is the content of a page, CSS is how it looks, and JavaScript is what happens when you click or type.",
                  "What does CSS control?", new[] { "The page's structure", "The page's appearance and layout", "The server's database" }, 1)
                  .Q("Which HTML tag creates a link?", new[] { "<p>", "<a>", "<h1>" }, 1),
                new TopicData("java", "Java",
                  new[] { "Which language runs on billions of devices, including Android apps?", "Do you have a book about Java?" },
                  "Java is an object-oriented language designed to be 'write once, run anywhere.' Java code is compiled to bytecode, which runs on the Java Virtual Machine (JVM) on any platform. Java is widely used for enterprise systems, Android development and large back-end services. It is strongly typed and uses automatic garbage collection to manage memory.",
                  "The JVM is what makes Java portable: the same bytecode runs on Windows, macOS and Linux.",
                  "What runs Java bytecode?", new[] { "The Java Virtual Machine", "A web browser only", "The BIOS" }, 0)
                  .Q("What does 'write once, run anywhere' mean?", new[] { "Code only runs once", "The same compiled code runs on many platforms", "You can only write one program" }, 1),
                new TopicData("c-cpp", "C and C++",
                  new[] { "Which languages are used to build operating systems and game engines?", "I'd like a book about C and C++." },
                  "C is a low-level, compiled language that gives programmers direct control over memory using pointers. It is used for operating systems, embedded devices and drivers. C++ extends C with object-oriented features and is popular for game engines, browsers and high-performance software. The catch is that programmers must manage memory themselves, and one mistake can crash the program.",
                  "C and C++ give up some safety for speed and control. Operating systems, game engines and browsers are still written in them.",
                  "What lets C programs work directly with memory addresses?", new[] { "Pointers", "Comments", "Indentation" }, 0)
                  .Q("What did C++ add to C?", new[] { "Object-oriented features", "Automatic web pages", "A graphical editor" }, 0),
                new TopicData("mobile-langs", "Kotlin and Swift",
                  new[] { "What languages are used to make phone apps?", "Is there a book about mobile app development languages?" },
                  "Kotlin is the preferred language for Android apps. It runs on the JVM, works alongside Java and adds modern features like null safety. Swift is Apple's language for iOS and macOS apps. It is fast and easy to read. Both languages help prevent common bugs, such as using a value that does not exist.",
                  "Null safety means the language helps you avoid crashes caused by missing values, a very common source of bugs.",
                  "Which language is preferred for Android apps?", new[] { "Swift", "Kotlin", "COBOL" }, 1)
                  .Q("Swift is mainly used to build apps for which devices?", new[] { "Apple platforms", "Printers", "Routers" }, 0),
                new TopicData("paradigms", "Programming Paradigms",
                  new[] { "Why do different languages make you write code in such different styles?", "I'd like to read about programming paradigms." },
                  "A paradigm is a style of programming. Procedural programming writes step-by-step instructions grouped into functions. Object-oriented programming organizes code around objects. Functional programming treats computation as evaluating functions and avoids changing data. Declarative programming, like SQL, describes what you want instead of how to get it. Many modern languages mix paradigms.",
                  "Most modern languages mix several paradigms. If you know more than one, you have more ways to solve the same problem.",
                  "Which paradigm avoids changing data and focuses on functions?", new[] { "Functional", "Procedural", "Assembly" }, 0)
                  .Q("SQL is an example of which style?", new[] { "Declarative", "Object-oriented only", "Machine code" }, 0),
            });

            Build(Category.Networking, new[]
            {
                new TopicData("routers-switches", "Routers and Switches",
                  new[] { "What's the difference between the boxes that connect my devices and the internet?", "Do you have a book about routers and switches?" },
                  "A switch connects devices within the same local network and forwards data to the right device using MAC addresses. A router connects different networks together, such as your home network and the internet, and forwards data using IP addresses. Most home routers also include a switch, a Wi-Fi access point and a firewall in one box.",
                  "Switches work inside a network; routers work between networks. Your home 'router' is usually several devices combined.",
                  "Which device connects different networks together?", new[] { "Switch", "Router", "Monitor" }, 1)
                  .Q("What address does a switch use to forward data?", new[] { "MAC address", "Email address", "Street address" }, 0),
                new TopicData("wifi", "Wi-Fi and Wireless Networks",
                  new[] { "How does my phone connect to the internet without any cables?", "I'd like a book about Wi-Fi." },
                  "Wi-Fi sends data using radio waves between devices and a wireless access point. Common frequency bands are 2.4 GHz, which reaches farther but is slower, and 5 GHz, which is faster but has shorter range. Walls and interference weaken the signal. Wi-Fi networks should be protected with WPA3 or WPA2 encryption and a strong password.",
                  "Pick 2.4 GHz for range or 5 GHz for speed, and put the router near the middle of the home, away from thick walls.",
                  "Which Wi-Fi band generally reaches farther?", new[] { "2.4 GHz", "5 GHz", "Both are equal" }, 0)
                  .Q("Which security standard should protect a Wi-Fi network?", new[] { "WPA3 or WPA2", "No password", "HTTP" }, 0),
                new TopicData("osi-model", "The OSI Model",
                  new[] { "How do network engineers break down how data travels?", "Is there a book about network layers?" },
                  "The OSI model splits networking into seven layers: Physical, Data Link, Network, Transport, Session, Presentation and Application. Each layer has a job and only talks to the layers next to it. For example, cables live in the Physical layer, IP addresses in the Network layer, TCP in the Transport layer and HTTP in the Application layer.",
                  "Layers make networks easier to understand and troubleshoot: you can check problems one layer at a time.",
                  "How many layers does the OSI model have?", new[] { "4", "7", "10" }, 1)
                  .Q("In which layer do IP addresses belong?", new[] { "Physical", "Network", "Application" }, 1),
                new TopicData("firewalls-vpn", "Firewalls and VPNs",
                  new[] { "How do companies keep their networks safe from outsiders?", "Do you have a book about firewalls and VPNs?" },
                  "A firewall monitors network traffic and blocks or allows it based on rules, acting like a security guard at the door. A VPN (Virtual Private Network) creates an encrypted tunnel over the internet so data travels privately, which is useful on public Wi-Fi or when working remotely. Many offices use both.",
                  "Firewalls control what gets in and out; VPNs protect data while it travels.",
                  "What does a VPN create?", new[] { "An encrypted tunnel for data", "A faster CPU", "A new email account" }, 0)
                  .Q("What does a firewall do?", new[] { "Filters traffic based on rules", "Cools the computer", "Prints documents" }, 0),
                new TopicData("mac-address", "MAC Addresses and ARP",
                  new[] { "Does every network card have its own permanent ID?", "I'd like to learn about hardware addresses." },
                  "A MAC (Media Access Control) address is a unique identifier given to a network interface by its manufacturer. It looks like 00:1A:2B:3C:4D:5E. Inside a local network, devices are found by MAC address. ARP (Address Resolution Protocol) is used to find which MAC address belongs to a given IP address on the local network.",
                  "IP addresses can change as you move between networks, but MAC addresses identify the hardware itself inside the local network.",
                  "What does ARP find?", new[] { "The MAC address for an IP address", "The fastest website", "The CPU temperature" }, 0)
                  .Q("Who assigns a MAC address?", new[] { "The manufacturer", "The user's email provider", "The web browser" }, 0),
            });

            Build(Category.ITChallenge, new[]
            {
                new TopicData("hexadecimal", "Hexadecimal Challenge",
                  new[] { "Why do colors in web design look like #FF8800?", "I want to practice the base-16 number system." },
                  "Hexadecimal is base 16. It uses the digits 0-9 and then the letters A-F for the values 10-15. One hex digit represents exactly four bits, so two hex digits make one byte. For example, FF equals 255, and 1A equals 16 + 10 = 26. Web colors use three pairs of hex digits for red, green and blue.",
                  "Hex is a compact way to write binary. Programmers see it in colors, memory addresses and MAC addresses.",
                  "What is hexadecimal FF in decimal?", new[] { "255", "100", "16" }, 0)
                  .Q("How many bits does one hex digit represent?", new[] { "2", "4", "8" }, 1),
                new TopicData("logic-gates", "Logic Gates",
                  new[] { "How do tiny circuits make decisions with ones and zeros?", "Do you have a book about AND, OR and NOT?" },
                  "Logic gates are the building blocks of digital circuits. An AND gate outputs 1 only if both inputs are 1. An OR gate outputs 1 if at least one input is 1. A NOT gate flips its input. Combining gates creates circuits that add numbers, store bits and eventually build entire CPUs.",
                  "Everything a computer does comes down to billions of tiny logic gates switching on and off.",
                  "When does an AND gate output 1?", new[] { "When both inputs are 1", "When either input is 1", "Never" }, 0)
                  .Q("What does a NOT gate do?", new[] { "Adds inputs", "Flips its input", "Stores a byte" }, 1),
                new TopicData("databases", "Databases and Normalization",
                  new[] { "How do big apps keep track of millions of users without mixing things up?", "I'd like a book about designing databases." },
                  "A relational database stores data in tables. A primary key uniquely identifies each row, and a foreign key links rows in different tables. Normalization organizes tables to remove duplicated data, so each fact is stored in one place. This prevents inconsistencies, such as a customer's address being updated in one table but not another.",
                  "Each row gets a primary key, and tables link to each other with foreign keys. Normalization keeps each fact in one place, so it stays correct when it changes.",
                  "What uniquely identifies each row in a table?", new[] { "A primary key", "A comment", "A font" }, 0)
                  .Q("What is the main goal of normalization?", new[] { "Remove duplicated data", "Make tables colorful", "Speed up the monitor" }, 0),
                new TopicData("apis", "APIs",
                  new[] { "How do apps get weather data or maps from other companies?", "Is there a book about APIs?" },
                  "An API (Application Programming Interface) is a set of rules that lets programs talk to each other. A web API usually receives HTTP requests and returns data, often formatted as JSON. For example, a weather app sends a request with a city name, and the weather service's API responds with the forecast. APIs often require a key to identify the caller.",
                  "With an API, your app can use a service someone else built, like maps or online payments, without writing it from scratch.",
                  "What data format do web APIs commonly return?", new[] { "JSON", "MP3", "EXE" }, 0)
                  .Q("Why do many APIs require a key?", new[] { "To identify and authorize the caller", "To make the screen brighter", "To compress images" }, 0),
                new TopicData("ai-basics", "Artificial Intelligence Basics",
                  new[] { "How do computers learn to recognize faces or answer questions?", "I'd like to read about artificial intelligence." },
                  "Artificial intelligence (AI) is the field of building systems that perform tasks that normally need human intelligence. Machine learning is a branch of AI where systems learn patterns from data instead of following hand-written rules. Neural networks, inspired by the brain, power image recognition and language models.",
                  "A model learns only from its examples. If the data is wrong or one-sided, its answers will be wrong or one-sided too.",
                  "How does machine learning differ from traditional programming?", new[] { "It learns patterns from data", "It never uses data", "It only works offline" }, 0)
                  .Q("Why does training data quality matter?", new[] { "AI results reflect the data it learned from", "It changes the computer's color", "It doesn't matter" }, 0),
            });
        }

        static void AddExtra(string id, string question, string[] choices, int correct)
        {
            // All is not filled yet at this point, so search the category lists.
            foreach (var list in perCategory.Values)
                foreach (var t in list)
                    if (t.Id == id) { t.Q(question, choices, correct); return; }
            UnityEngine.Debug.LogWarning("TechLib: unknown topic id for follow-up: " + id);
        }

        static void AddExtraFollowUps()
        {
            // Basic IT
            AddExtra("bits-bytes", "Which is larger: a megabyte or a gigabyte?", new[] { "Megabyte", "Gigabyte", "They are equal" }, 1);
            AddExtra("hardware-software", "Which of these is hardware?", new[] { "A spreadsheet app", "A processor", "An operating system" }, 1);
            AddExtra("operating-systems", "Which of these is an operating system?", new[] { "Linux", "Google Chrome", "Microsoft Word" }, 0);
            AddExtra("files-storage", "What is cloud storage?", new[] { "Files saved on remote servers", "Files saved on a floppy", "Files that disappear" }, 0);
            AddExtra("cyber-basics", "What does two-factor authentication add?", new[] { "A second proof of identity", "A second monitor", "Faster downloads" }, 0);
            // Computer Systems
            AddExtra("cpu", "Why do modern CPUs have multiple cores?", new[] { "To work on several tasks at once", "To store more files", "To display colors" }, 0);
            AddExtra("ram", "Why is RAM used instead of storage for running programs?", new[] { "It is much faster", "It is permanent", "It is cheaper per GB" }, 0);
            AddExtra("storage-devices", "Which drive type stores data on spinning platters?", new[] { "SSD", "HDD", "RAM" }, 1);
            AddExtra("motherboard-io", "Which of these is an input device?", new[] { "Speakers", "Keyboard", "Monitor" }, 1);
            AddExtra("fetch-execute", "What happens during the decode step?", new[] { "The CPU works out what the instruction means", "The CPU turns off", "Data is printed" }, 0);
            // Programming
            AddExtra("variables", "Which data type stores true or false?", new[] { "String", "Boolean", "Float" }, 1);
            AddExtra("control-flow", "Which loop repeats while a condition stays true?", new[] { "while loop", "if statement", "return" }, 0);
            AddExtra("functions", "What is a value passed into a function called?", new[] { "A parameter", "A pixel", "A port" }, 0);
            AddExtra("oop", "Which OOP idea lets a class reuse a parent class?", new[] { "Encapsulation", "Inheritance", "Compilation" }, 1);
            AddExtra("algorithms-bigo", "Which grows fastest as input gets bigger?", new[] { "O(1)", "O(n)", "O(n squared)" }, 2);
            // Programming Languages
            AddExtra("compiled-interpreted", "Which is usually faster at running?", new[] { "Compiled programs", "Interpreted programs", "They are always equal" }, 0);
            AddExtra("python", "Which field commonly uses Python?", new[] { "Data science", "Painting walls", "Cooking" }, 0);
            AddExtra("javascript", "Is JavaScript the same as Java?", new[] { "Yes, identical", "No, they are different languages", "JavaScript is a Java library" }, 1);
            AddExtra("csharp", "What does 'statically typed' mean?", new[] { "Types are checked before running", "The code never changes", "Variables have no types" }, 0);
            AddExtra("sql", "Which clause filters rows in SQL?", new[] { "WHERE", "COLOR", "PRINT" }, 0);
            // Networking
            AddExtra("lan-wan", "What kind of network does a school usually have?", new[] { "LAN", "WAN", "Satellite" }, 0);
            AddExtra("ip-address", "Why was IPv6 created?", new[] { "IPv4 was running out of addresses", "IPv4 was too fast", "To replace Wi-Fi" }, 0);
            AddExtra("dns", "Why is DNS often called the phone book of the internet?", new[] { "It matches names to numbers", "It stores phone calls", "It lists all users" }, 0);
            AddExtra("http-web", "What does status code 404 mean?", new[] { "OK", "Not found", "Server is fast" }, 1);
            AddExtra("tcp-udp", "Which protocol suits live video calls?", new[] { "UDP", "TCP", "FTP" }, 0);
            // IT Challenge
            AddExtra("binary-counting", "What is binary 1000 in decimal?", new[] { "4", "8", "16" }, 1);
            AddExtra("debugging", "What is a breakpoint?", new[] { "A place where the debugger pauses the program", "A broken keyboard key", "The end of the file" }, 0);
            AddExtra("git", "What does a branch let you do?", new[] { "Work on a feature separately", "Delete history", "Speed up the CPU" }, 0);
            AddExtra("encryption", "In asymmetric encryption, which key decrypts?", new[] { "The public key", "The private key", "No key is needed" }, 1);
            AddExtra("cloud", "What does SaaS stand for?", new[] { "Software as a Service", "Storage and a Server", "System and Security" }, 0);
        }
    }
}
