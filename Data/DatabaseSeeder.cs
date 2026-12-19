using System.Text.Json;
using GymManagement.Contexts;
using GymManagement.Entities;

namespace GymManagement.Data;

// static helper - no object needs to be created to call seedplans
public static class DatabaseSeeder
{
    // void => the method performs work without returning a value
    public static void SeedPlans(GymDbContext context, string contentRootPath)
    {
        // seed only when plans are missing - keep any changes made later
        if (context.Plans.Any())
            return;

        // path.combine - creates the path to the seed json file
        var filePath = Path.Combine(contentRootPath, "Data", "Seed", "plans.json");
        // read the whole file as text
        var json = File.ReadAllText(filePath);
        // deserialize => convert json text to a list of plan objects
        var plans = JsonSerializer.Deserialize<List<Plan>>(json);

        // guard clause - stop if the file produced no plans
        if (plans is null || plans.Count == 0)
            return;

        // add all plans to the context; savechanges writes them to sql server
        context.Plans.AddRange(plans);
        context.SaveChanges();
    }
}
