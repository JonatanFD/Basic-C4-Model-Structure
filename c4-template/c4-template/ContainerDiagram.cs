using Structurizr;

namespace c4_template.c4_template;

public class ContainerDiagram : IDiagram
{
    private C4 Project { get; set; }
    private ContextDiagram Context { get; set; } 
    
    public Container WebApp { get; set; }
    public Container ApiServer { get; set; }
    public Container Database { get; set; }
    public Container MessageBroker { get; set; }
    
    public ContainerDiagram(C4 project, ContextDiagram context)
    {
        Project = project;
        Context = context;
        
        WebApp = Context.MainSystem.AddContainer("Web Application", "Allows users to interact with the system.", "React - TypeScript");
        WebApp.AddTags(nameof(WebApp));
        
        ApiServer = Context.MainSystem.AddContainer("API Server", "Handles business logic and data processing.", "Spring Boot - Java 24");
        ApiServer.AddTags(nameof(ApiServer));
        
        Database = Context.MainSystem.AddContainer("Database", "Stores user and application data.", "PostgreSQL");
        Database.AddTags(nameof(Database));
        
        MessageBroker = Context.MainSystem.AddContainer("Message Broker", "Facilitates asynchronous communication between services.", "Kafka");
        MessageBroker.AddTags(nameof(MessageBroker));
        
    }


    public void AddToProject()
    {
        var containerView = Project.ViewSet.CreateContainerView(Context.MainSystem, "Main System - Containers", "");
        containerView.AddAllElements();
        containerView.AddAllPeople();
    }
    
    public void ApplyStyles()
    {
        var styles = Project.ViewSet.Configuration.Styles;
        
        // Styles for Containers
        styles.Add(new ElementStyle(nameof(WebApp)) { Background = "#6CB33F", Color = "#000000", Shape = Shape.WebBrowser });
        styles.Add(new ElementStyle(nameof(ApiServer)) { Background = "#F3853C", Color = "#000000", Shape = Shape.RoundedBox });
        styles.Add(new ElementStyle(nameof(Database)) { Background = "#F5DA81", Color = "#000000", Shape = Shape.Cylinder });
        styles.Add(new ElementStyle(nameof(MessageBroker)) { Background = "#FCC73B", Color = "#000000", Shape = Shape.Cylinder });
    }

    public void Generate()
    {
        Context.User1.Uses(WebApp, "Use");
        Context.User2.Uses(WebApp, "Use");
        Context.User3.Uses(WebApp, "Use");
        WebApp.Uses(ApiServer, "Sends requests to", "HTTPS/REST");
        ApiServer.Uses(Database, "Reads from and writes to", "JDBC");
        ApiServer.Uses(MessageBroker, "Publishes events to", "Kafka Protocol");
        MessageBroker.Uses(ApiServer, "Sends events to", "Kafka Protocol");
        
        ApplyStyles();
        AddToProject();
    }
}