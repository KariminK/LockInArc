public class Exercise : EntityBase
{
    public string Name { get; private set; } = null!;
    public string TrainedMuscles { get; private set; } = null!;
    public string Type { get; private set; } = null!;

    private Exercise() { }

    private Exercise(string name, string trainedMuscles, string type)
    {
        Name = name;
        TrainedMuscles = trainedMuscles;
        Type = type;
    }

    public static Exercise Create(string name, string trainedMuscles, string type)
    {
        ValidateInputs(name, trainedMuscles, type);
        return new Exercise(name, trainedMuscles, type);
    }

    public void Update(string name, string trainedMuscles, string type)
    {
        ValidateInputs(name, trainedMuscles, type);
        Name = name;
        TrainedMuscles = trainedMuscles;
        Type = type;

        UpdateLastModified();
    }

    private static void ValidateInputs(string name, string trainedMuscles, string type)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name cannot be empty");
        if (string.IsNullOrWhiteSpace(trainedMuscles)) throw new ArgumentException("Trained muscles cannot be empty");
        if (string.IsNullOrWhiteSpace(type)) throw new ArgumentException("Type cannot be empty");
    }
}