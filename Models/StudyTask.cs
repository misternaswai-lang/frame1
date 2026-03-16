namespace StudyTasksApi.Models;

public class StudyTask
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public int Difficulty { get; set; }

    public string Subject { get; set; } = "";
}
