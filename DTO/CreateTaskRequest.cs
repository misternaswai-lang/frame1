namespace StudyTasksApi.DTO;

public class CreateTaskRequest
{
    public string Name { get; set; } = "";

    public int Difficulty { get; set; }

    public string Subject { get; set; } = "";
}
