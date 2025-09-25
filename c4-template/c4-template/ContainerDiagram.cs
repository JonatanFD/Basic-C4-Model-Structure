namespace c4_template.c4_template;

public class ContainerDiagram : IDiagram
{
    private C4 Project { get; set; }
    private ContextDiagram Context { get; set; } 
    
    public ContainerDiagram(C4 project, ContextDiagram context)
    {
        Project = project;
        Context = context;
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