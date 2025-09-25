using c4_template.c4_template;
using Structurizr;
using Structurizr.Api;

namespace c4_template;


public class C4
{
    private string ApiKey { set; get; }
    private string ApiSecret { set; get; }
    private long WorkspaceId { set; get; }
    private string WorkspaceName { set; get; }
    private string WorkspaceDescription { set; get; }
    
    private StructurizrClient Project { get; set; }
    private Workspace Workspace { get; set; }
    public Model Model { get; set; }
    public ViewSet ViewSet { get; set; }


    public C4()
    {
        ApiKey = "YourApiKey";
        ApiSecret = "YourApiSecret";
        WorkspaceId = 000000; // Your Workspace ID
        
        WorkspaceName = "C4 Template";
        WorkspaceDescription = "Basic C4 Model Template Written in C#";
        
        Project = new StructurizrClient(ApiKey, ApiSecret);
        Workspace = new Workspace(WorkspaceName, WorkspaceDescription);
        Model = Workspace.Model;
        ViewSet = Workspace.Views;
    }

    public void Generate()
    {
        Console.WriteLine("Generating C4 Model...");
        var context = new ContextDiagram(this);
        context.Generate();
        Console.WriteLine("Context Diagram Generated!");

        var container = new ContainerDiagram(this, context);
        container.Generate();
        Console.WriteLine("Container Diagram Generated!");

        
        Project.PutWorkspace(WorkspaceId, Workspace);
        Console.WriteLine("C4 Model generated!");
    }

}