public class TrainingPlan : EntityBase
{
    public string Name { get; private set; } = null!;
    public string Goal { get; private set; } = null!;
    public int TrainingDays { get; private set; }

    private TrainingPlan() { }

    private TrainingPlan(string name, string goal, int trainingDays)
    {
        Name = name;
        Goal = goal;
        TrainingDays = trainingDays;
    }

    public static TrainingPlan Create(string name, string goal, int trainingDays)
    {
        ValidateInputs(name, goal, trainingDays);
        return new TrainingPlan(name, goal, trainingDays);
    }
    public void Update(string name, string goal, int trainingDays)
    {
        ValidateInputs(name, goal, trainingDays);
        Name = name;
        Goal = goal;
        TrainingDays = trainingDays;

        UpdateLastModified();
    }

    private static void ValidateInputs(string name, string goal, int trainingDays)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be null or empty");
        if (string.IsNullOrWhiteSpace(goal)) throw new ArgumentException("Goal cannot be null or empty");
        if (trainingDays < 1 || trainingDays > 7) throw new ArgumentException("Training days must be between 1 and 7");
    }
}