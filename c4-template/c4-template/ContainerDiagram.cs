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
    }


    public void ApplyStyles()
    {
    }

    public void Generate()
    {
        
        ApplyStyles();
        AddToProject();
    }
}