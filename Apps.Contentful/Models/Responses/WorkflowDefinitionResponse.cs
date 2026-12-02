using Apps.Contentful.Models.Entities;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Contentful.Models.Responses;

public class WorkflowDefinitionResponse
{
    [Display("Workflow ID")] 
    public string WorkflowId { get; set; } = string.Empty;
    
    [Display("Workflow definition ID")]
    public string WorkflowDefinitionId { get; set; } = string.Empty;

    [Display("Workflow definition name")]
    public string Name { get; set; } = string.Empty;

    [Display("Workflow definition description")]
    public string Description { get; set; } = string.Empty;

    [Display("Entry ID")]
    public string EntryId { get; set; } = string.Empty;

    [Display("Locale")]
    public string? Locale { get; set; }

    [Display("Variable value preset ID")]
    public string? VariableValuePresetId { get; set; }

    [Display("Current step")]
    public WorkflowStep CurrentStep { get; set; } = new ();
    
    [Display("Previous step")]
    public WorkflowStep? PreviousStep { get; set; } = new ();
    
    [Display("Next step")]
    public WorkflowStep? NextStep { get; set; } = new ();

    [Display("Latest comment")]
    public string? Comment { get; set; }

    [Display("All comments")]
    public List<WorkflowComment>? Comments { get; set; }
}