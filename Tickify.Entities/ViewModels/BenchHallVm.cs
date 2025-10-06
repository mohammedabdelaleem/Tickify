namespace Tickify.Entities.ViewModels;
public class BenchHallVm
{
	public Bench Bench { get; set; }
	public IEnumerable<SelectListItem> Halls { get; set; } = [];
}

