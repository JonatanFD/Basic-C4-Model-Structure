using Structurizr;

namespace c4_template.c4_template;

public class ContextDiagram : IDiagram
{
    private C4 Project { get; set; }
    
    public Person User1 { get; set; }
    public Person User2 { get; set; }
    public Person User3 { get; set; }
    
    public SoftwareSystem MainSystem { get; set; }
    
    public SoftwareSystem ExternalSystem1 { get; set; }
    public SoftwareSystem ExternalSystem2 { get; set; }
    
    public ContextDiagram(C4 project)
    {
        Project = project;
        
        User1 = Project.Model.AddPerson("User 1", "Description for User 1.");
        User1.AddTags(nameof(User1));
        User2 = Project.Model.AddPerson("User 2", "Description for User 2.");
        User2.AddTags(nameof(User2));
        User3 = Project.Model.AddPerson("User 3", "Description for User 3.");
        User3.AddTags(nameof(User3));
        
        MainSystem = Project.Model.AddSoftwareSystem("Main System", "Description for Main System.");
        MainSystem.AddTags(nameof(MainSystem));
        
        ExternalSystem1 = Project.Model.AddSoftwareSystem("External System 1", "Description for External System 1.");
        ExternalSystem1.AddTags(nameof(ExternalSystem1));
        ExternalSystem2 = Project.Model.AddSoftwareSystem("External System 2", "Description for External System 2.");
        ExternalSystem2.AddTags(nameof(ExternalSystem2));
    }

    public void Generate()
    {
        
        User1.Uses(MainSystem, "Use");
        User2.Uses(MainSystem, "Use");
        User3.Uses(MainSystem, "Use");
        
        MainSystem.Uses(ExternalSystem1, "Use External System 1 for ...");
        MainSystem.Uses(ExternalSystem2, "Use External System 2 for ...");
        
        ApplyStyles();
        AddToProject();
    }

    public void ApplyStyles()
    {
        var styles = Project.ViewSet.Configuration.Styles;
    
        // Basic Styles for every person
        styles.Add(new ElementStyle(nameof(Tags.Person)) {Background = "#FF1420", Shape = Shape.RoundedBox, Color = "#FFFFFF"});
    }

    public void AddToProject()
    {
        var contextView = Project.ViewSet.CreateSystemContextView(MainSystem, "Main System Context", "");
        contextView.AddAllSoftwareSystems();
        contextView.AddAllPeople();
    }
}