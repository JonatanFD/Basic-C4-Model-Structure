
using Structurizr;

namespace c4_template.c4_template.Components;

public class Basic : IDiagram
{
    private C4 Project { get; set; }
    private ContextDiagram Context { get; set; }
    private ContainerDiagram Container { get; set; }
    
    public Component MyComponent { get; set; }
    
    public Basic(C4 project, ContextDiagram context, ContainerDiagram container)
    {
        Project = project;
        Context = context;
        Container = container;
        
        MyComponent = container.ApiServer.AddComponent("My Component", "Description of my component", "Technology");
    }

    public void Generate()
    {
        MyComponent.Uses(Container.MessageBroker, "Uses");
        
        ApplyStyles();
        AddToProject();
    }

    public void ApplyStyles()
    {
        var styles = Project.ViewSet.Configuration.Styles;
        
        styles.Add(new ElementStyle(Tags.Component) { Background = "#FCC73B", Color = "#000000", Shape = Shape.Component });
    }

    public void AddToProject()
    {
        var view = Project.ViewSet.CreateComponentView(Container.ApiServer, "Api Server Demo", "");
        view.Title = "Api Server Component View";
        
        view.Add(MyComponent);
    }
}