using Apps.Contentful.Models.Responses;
using Newtonsoft.Json.Linq;

namespace Apps.Contentful.Models.Dtos;

public class WorkflowDefinitionDto
{
    public string Name { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;

    public List<WorkflowStep> Steps { get; set; } = new();

    public SystemObjectDto Sys { get; set; } = new();

    public List<WorkflowAppliesToDto> AppliesTo { get; set; } = new();
}

public class WorkflowAppliesToDto
{
    public string LinkType { get; set; } = string.Empty;

    public List<WorkflowVariableDto> Variables { get; set; } = new();

    public List<WorkflowVariableValuePresetDto> VariableValuePresets
    { get; set; } = new();
}

public class WorkflowVariableDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;
}

public class WorkflowVariableValuePresetDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public List<WorkflowVariableValueDto> VariableValues
    { get; set; } = new();
}

public class WorkflowVariableValueDto
{
    public WorkflowSystemIdentifierDto Variable
    { get; set; } = new();

    public JToken? Value { get; set; }
}