1. Choosing the SDLC model

• (A) Flight-control software: Waterfall or Spiral. Requirements are fixed, risk is high, and testing must be rigorous.
• (B) Food-delivery startup app: Agile/Scrum or RAD. Requirements change fast and time-to-market matters most.
• Stable requirements suit Waterfall. Low risk tolerance suits Spiral's risk analysis. Waterfall tests late, while Agile tests every sprint.

2. Hidden trade-offs of RAD
Prototyping instead of heavy planning builds up architectural debt. No capacity planning means scalability and reliability suffer, mission-critical systems need high availability, and there is no deep risk analysis. Late rework follows.

3. Balancing principles
Yes. Forcing DRY creates complicated abstractions (against KISS), and adding layers "just in case" violates YAGNI. For example, a small to-do app with repository interfaces, factories, services and a plugin system, where one simple class would do.

4. Economics of testing
An early error is only a document fix, while a late error means redesign, recoding, retesting and deployment costs. Early defects compound as later work builds on them. TDD catches defects immediately, CI finds integration problems while changes are small, and code reviews catch flaws before testing.

5. MSIL, JIT and platform independence
MSIL is independent of the CPU, and the JIT turns it into native code. But a "platform" is OS plus CPU, and the traditional .NET Framework (CLR and class libraries) runs only on Windows. Mono is a third-party framework that lets .NET applications run on other operating systems.

6. Managed vs unmanaged code
Managed code gets garbage collection, type safety, array bounds checking and exception handling from the CLR, while unmanaged Win32 code has no such protection. MSIL and the CTS let C# and VB.NET work together, because string and String map to the same type deriving from System.Object.

7. DLL Hell
Assemblies carry version info in a manifest and metadata. Strong names give unique identity, the GAC stores shared assemblies, and private assemblies stay in the application's folder. Different versions run side by side. A namespace is a logical grouping of classes, while an assembly is the physical .exe/.dll unit of deployment.

8. ADO.NET vs Entity Framework
Manual connections and DataSets mean opening connections, fetching data, and converting between DataSets and objects, which is error-prone. Entity Framework (an ORM) automates this and maps tables to .NET objects, and LINQ queries SQL, XML and collections in one way. The trade-off is less control over the exact SQL and some overhead.

9. Event-driven programming
A WinForms app runs a main loop that waits for events. The user clicks, the OS signals the app, the Button raises its Click event, and the listener (a delegate subscription such as button1.Click += handler or a lambda) calls the event handler. After the code runs, control returns to the loop.

10. SDI, MDI, Explorer

1. Unit converter: SDI.
2. Multi-window spreadsheet editor: MDI.
3. Department hierarchy directory: Explorer interface (TreeView + ListView).

Closing an MDI parent closes all its child forms. Container controls: Panel and GroupBox group controls, TabControl gives pages, and SplitContainer gives resizable panes.