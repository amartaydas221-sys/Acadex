using AcadexMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AcadexMvc.Models.ViewModels;

public class BuildRoadmapViewModel
{
    public RoadmapRequest Request { get; set; } = new();
    public List<SelectListItem> CareerPathOptions { get; set; } = new();
    public List<RoadmapRequest> RecentRequests { get; set; } = new();
    public bool UsingDatabase { get; set; }
}
