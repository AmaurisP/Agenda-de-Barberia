using Microsoft.AspNetCore.Mvc.RazorPages;
using AgendaBarberia.Services;

public class IndexModel : PageModel
{
    private readonly DataStore _store;
    public IndexModel(DataStore store){ _store = store; }
    public void OnGet() {}
}
